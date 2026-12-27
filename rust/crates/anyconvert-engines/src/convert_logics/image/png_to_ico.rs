//! Converter logic: PNG -> ICO.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PngToIco;

impl ConversionEngine for PngToIco {
    fn name(&self) -> &str { "png_to_ico" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("png", "PNG Image", &["png"], "image/png"),
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "png" && to == "ico"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Ico, options)
    }
}
