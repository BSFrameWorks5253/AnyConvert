//! Converter logic: GIF -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct GifToJpg;

impl ConversionEngine for GifToJpg {
    fn name(&self) -> &str { "gif_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "gif" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
