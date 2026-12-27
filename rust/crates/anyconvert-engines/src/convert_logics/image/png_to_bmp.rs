//! Converter logic: PNG -> BMP.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PngToBmp;

impl ConversionEngine for PngToBmp {
    fn name(&self) -> &str { "png_to_bmp" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("png", "PNG Image", &["png"], "image/png"),
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "png" && to == "bmp"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Bmp, options)
    }
}
