//! Converter logic: GIF -> BMP.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct GifToBmp;

impl ConversionEngine for GifToBmp {
    fn name(&self) -> &str { "gif_to_bmp" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "gif" && to == "bmp"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Bmp, options)
    }
}
