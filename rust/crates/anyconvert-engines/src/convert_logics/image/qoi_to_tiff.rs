//! Converter logic: QOI -> TIFF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct QoiToTiff;

impl ConversionEngine for QoiToTiff {
    fn name(&self) -> &str { "qoi_to_tiff" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "qoi" && to == "tiff"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tiff, options)
    }
}
