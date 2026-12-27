//! Converter logic: ICO -> GIF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct IcoToGif;

impl ConversionEngine for IcoToGif {
    fn name(&self) -> &str { "ico_to_gif" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ico" && to == "gif"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Gif, options)
    }
}
