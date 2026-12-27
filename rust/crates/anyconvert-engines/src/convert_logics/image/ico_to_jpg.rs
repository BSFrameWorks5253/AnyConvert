//! Converter logic: ICO -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct IcoToJpg;

impl ConversionEngine for IcoToJpg {
    fn name(&self) -> &str { "ico_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ico" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
