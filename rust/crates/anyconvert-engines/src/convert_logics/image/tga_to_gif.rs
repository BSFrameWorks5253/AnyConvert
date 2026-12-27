//! Converter logic: TGA -> GIF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TgaToGif;

impl ConversionEngine for TgaToGif {
    fn name(&self) -> &str { "tga_to_gif" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tga" && to == "gif"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Gif, options)
    }
}
