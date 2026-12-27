//! Converter logic: QOI -> TGA.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct QoiToTga;

impl ConversionEngine for QoiToTga {
    fn name(&self) -> &str { "qoi_to_tga" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "qoi" && to == "tga"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tga, options)
    }
}
