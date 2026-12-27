//! Converter logic: JPG -> GIF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct JpgToGif;

impl ConversionEngine for JpgToGif {
    fn name(&self) -> &str { "jpg_to_gif" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "jpg" && to == "gif"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Gif, options)
    }
}
