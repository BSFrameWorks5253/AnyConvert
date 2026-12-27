//! Converter logic: QOI -> ICO.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct QoiToIco;

impl ConversionEngine for QoiToIco {
    fn name(&self) -> &str { "qoi_to_ico" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "qoi" && to == "ico"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Ico, options)
    }
}
