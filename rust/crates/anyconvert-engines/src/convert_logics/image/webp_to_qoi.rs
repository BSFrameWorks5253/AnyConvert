//! Converter logic: WEBP -> QOI.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct WebpToQoi;

impl ConversionEngine for WebpToQoi {
    fn name(&self) -> &str { "webp_to_qoi" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("webp", "WebP Image", &["webp"], "image/webp"),
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "webp" && to == "qoi"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Qoi, options)
    }
}
