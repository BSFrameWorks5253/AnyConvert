//! Converter logic: TGA -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TgaToJpg;

impl ConversionEngine for TgaToJpg {
    fn name(&self) -> &str { "tga_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tga" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
