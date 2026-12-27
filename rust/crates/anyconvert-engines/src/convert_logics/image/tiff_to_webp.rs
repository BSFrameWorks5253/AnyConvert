//! Converter logic: TIFF -> WEBP.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TiffToWebp;

impl ConversionEngine for TiffToWebp {
    fn name(&self) -> &str { "tiff_to_webp" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
            img_format("webp", "WebP Image", &["webp"], "image/webp"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tiff" && to == "webp"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::WebP, options)
    }
}
