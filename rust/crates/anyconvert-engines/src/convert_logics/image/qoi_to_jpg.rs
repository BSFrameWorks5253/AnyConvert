//! Converter logic: QOI -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct QoiToJpg;

impl ConversionEngine for QoiToJpg {
    fn name(&self) -> &str { "qoi_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "qoi" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
