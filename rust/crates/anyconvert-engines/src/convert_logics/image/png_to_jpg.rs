//! Converter logic: PNG -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PngToJpg;

impl ConversionEngine for PngToJpg {
    fn name(&self) -> &str { "png_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("png", "PNG Image", &["png"], "image/png"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "png" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
