//! Converter logic: BMP -> JPG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct BmpToJpg;

impl ConversionEngine for BmpToJpg {
    fn name(&self) -> &str { "bmp_to_jpg" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "bmp" && to == "jpg"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Jpeg, options)
    }
}
