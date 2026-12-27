//! Converter logic: ICO -> WEBP.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct IcoToWebp;

impl ConversionEngine for IcoToWebp {
    fn name(&self) -> &str { "ico_to_webp" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
            img_format("webp", "WebP Image", &["webp"], "image/webp"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ico" && to == "webp"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::WebP, options)
    }
}
