//! Converter logic: PPM -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PpmToJpg;

impl ConversionEngine for PpmToJpg {
    fn name(&self) -> &str { "ppm_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ppm", "PNM / PPM Image", &["ppm", "pgm", "pbm", "pnm"], "image/x-portable-anymap"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ppm" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
