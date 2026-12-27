//! Converter logic: JPG -> TGA.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct JpgToTga;

impl ConversionEngine for JpgToTga {
    fn name(&self) -> &str { "jpg_to_tga" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "jpg" && to == "tga"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tga, options)
    }
}
