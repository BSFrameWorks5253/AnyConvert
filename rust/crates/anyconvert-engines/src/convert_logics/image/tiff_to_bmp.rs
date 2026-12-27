//! Converter logic: TIFF -> BMP.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TiffToBmp;

impl ConversionEngine for TiffToBmp {
    fn name(&self) -> &str { "tiff_to_bmp" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tiff" && to == "bmp"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Bmp, options)
    }
}
