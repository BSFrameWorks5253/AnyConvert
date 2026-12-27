//! Shared image decode/resize/encode helpers used by per-conversion image scripts.

use anyconvert_core::{ConvertError, ConvertOptions, ConvertResult, FormatCategory, FormatInfo};
use image::imageops::FilterType;
use image::ImageFormat;
use std::fs::File;
use std::io::BufWriter;
use std::path::Path;

pub fn img_format(id: &str, name: &str, exts: &[&str], mime: &str) -> FormatInfo {
    FormatInfo {
        id: id.into(),
        name: name.into(),
        category: FormatCategory::Image,
        extensions: exts.iter().map(|s| (*s).into()).collect(),
        mime: mime.into(),
        can_read: true,
        can_write: true,
    }
}

pub fn convert_image(input: &Path, output: &Path, target: ImageFormat, options: &ConvertOptions) -> ConvertResult<()> {
    let mut img = image::open(input)
        .map_err(|e| ConvertError::Engine(format!("failed to decode image: {e}")))?;

    if let (Some(mw), Some(mh)) = (options.max_width, options.max_height) {
        img = img.resize(mw, mh, FilterType::Lanczos3);
    } else if let Some(mw) = options.max_width {
        if img.width() > mw {
            img = img.resize(mw, u32::MAX, FilterType::Lanczos3);
        }
    } else if let Some(mh) = options.max_height {
        if img.height() > mh {
            img = img.resize(u32::MAX, mh, FilterType::Lanczos3);
        }
    }

    let file = File::create(output)?;
    let mut writer = BufWriter::new(file);

    match target {
        ImageFormat::Jpeg => {
            let rgb = img.to_rgb8();
            let mut enc = image::codecs::jpeg::JpegEncoder::new_with_quality(
                &mut writer,
                options.quality.clamp(1, 100),
            );
            enc.encode_image(&rgb)
                .map_err(|e| ConvertError::Engine(format!("failed to encode JPEG: {e}")))?;
        }
        ImageFormat::Ico => {
            let resized = if img.width() > 256 || img.height() > 256 {
                img.resize(256, 256, FilterType::Lanczos3)
            } else {
                img
            };
            resized
                .write_to(&mut writer, ImageFormat::Ico)
                .map_err(|e| ConvertError::Engine(format!("failed to encode ICO: {e}")))?;
        }
        ImageFormat::Pnm => {
            img.to_rgb8()
                .write_to(&mut writer, ImageFormat::Pnm)
                .map_err(|e| ConvertError::Engine(format!("failed to encode PNM: {e}")))?;
        }
        other => {
            img.write_to(&mut writer, other)
                .map_err(|e| ConvertError::Engine(format!("failed to encode image: {e}")))?;
        }
    }

    Ok(())
}
