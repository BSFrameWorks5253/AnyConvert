//! Converter logic: WEBP -> ICO.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct WebpToIco;

impl ConversionEngine for WebpToIco {
    fn name(&self) -> &str { "webp_to_ico" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("webp", "WebP Image", &["webp"], "image/webp"),
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "webp" && to == "ico"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Ico, options)
    }
}
