//! Converter logic: GIF -> ICO.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct GifToIco;

impl ConversionEngine for GifToIco {
    fn name(&self) -> &str { "gif_to_ico" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "gif" && to == "ico"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Ico, options)
    }
}
