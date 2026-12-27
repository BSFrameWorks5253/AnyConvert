//! Converter logic: QOI -> PPM.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct QoiToPpm;

impl ConversionEngine for QoiToPpm {
    fn name(&self) -> &str { "qoi_to_ppm" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("qoi", "QOI Image", &["qoi"], "image/qoi"),
            img_format("ppm", "PNM / PPM Image", &["ppm", "pgm", "pbm", "pnm"], "image/x-portable-anymap"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "qoi" && to == "ppm"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Pnm, options)
    }
}
