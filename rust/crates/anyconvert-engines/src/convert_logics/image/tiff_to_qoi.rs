//! Converter logic: TIFF -> QOI.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TiffToQoi;

impl ConversionEngine for TiffToQoi {
    fn name(&self) -> &str { "tiff_to_qoi" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tiff" && to == "qoi"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Qoi, options)
    }
}
