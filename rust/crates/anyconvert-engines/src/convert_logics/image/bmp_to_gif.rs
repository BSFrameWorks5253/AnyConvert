//! Converter logic: BMP -> GIF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct BmpToGif;

impl ConversionEngine for BmpToGif {
    fn name(&self) -> &str { "bmp_to_gif" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "bmp" && to == "gif"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Gif, options)
    }
}
