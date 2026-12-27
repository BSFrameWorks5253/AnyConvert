//! Converter logic: GIF -> TGA.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct GifToTga;

impl ConversionEngine for GifToTga {
    fn name(&self) -> &str { "gif_to_tga" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "gif" && to == "tga"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tga, options)
    }
}
