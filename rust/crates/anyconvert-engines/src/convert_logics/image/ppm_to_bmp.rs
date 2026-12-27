//! Converter logic: PPM -> BMP.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PpmToBmp;

impl ConversionEngine for PpmToBmp {
    fn name(&self) -> &str { "ppm_to_bmp" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ppm", "PNM / PPM Image", &["ppm", "pgm", "pbm", "pnm"], "image/x-portable-anymap"),
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ppm" && to == "bmp"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Bmp, options)
    }
}
