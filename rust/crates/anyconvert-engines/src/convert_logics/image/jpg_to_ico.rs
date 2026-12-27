//! Converter logic: JPG -> ICO.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct JpgToIco;

impl ConversionEngine for JpgToIco {
    fn name(&self) -> &str { "jpg_to_ico" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "jpg" && to == "ico"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Ico, options)
    }
}
