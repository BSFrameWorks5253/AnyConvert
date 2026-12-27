//! Converter logic: PPM -> TGA.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PpmToTga;

impl ConversionEngine for PpmToTga {
    fn name(&self) -> &str { "ppm_to_tga" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ppm", "PNM / PPM Image", &["ppm", "pgm", "pbm", "pnm"], "image/x-portable-anymap"),
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ppm" && to == "tga"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tga, options)
    }
}
