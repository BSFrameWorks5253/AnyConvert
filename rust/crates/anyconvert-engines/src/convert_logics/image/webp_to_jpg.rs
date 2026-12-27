//! Converter logic: WEBP -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct WebpToJpg;

impl ConversionEngine for WebpToJpg {
    fn name(&self) -> &str { "webp_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("webp", "WebP Image", &["webp"], "image/webp"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "webp" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
