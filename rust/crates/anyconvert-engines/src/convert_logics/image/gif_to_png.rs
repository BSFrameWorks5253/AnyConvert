//! Converter logic: GIF -> PNG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct GifToPng;

impl ConversionEngine for GifToPng {
    fn name(&self) -> &str { "gif_to_png" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
            img_format("png", "PNG Image", &["png"], "image/png"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "gif" && to == "png"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Png, options)
    }
}
