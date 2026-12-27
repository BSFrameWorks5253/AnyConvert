//! Converter logic: BMP -> QOI.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct BmpToQoi;

impl ConversionEngine for BmpToQoi {
    fn name(&self) -> &str { "bmp_to_qoi" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "bmp" && to == "qoi"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Qoi, options)
    }
}
