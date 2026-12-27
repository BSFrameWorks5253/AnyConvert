//! Converter logic: PNG -> QOI.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PngToQoi;

impl ConversionEngine for PngToQoi {
    fn name(&self) -> &str { "png_to_qoi" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("png", "PNG Image", &["png"], "image/png"),
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "png" && to == "qoi"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Qoi, options)
    }
}
