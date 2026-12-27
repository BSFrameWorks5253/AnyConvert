//! Converter logic: JPG -> BMP.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct JpgToBmp;

impl ConversionEngine for JpgToBmp {
    fn name(&self) -> &str { "jpg_to_bmp" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("jpg", "JPEG Image", &["jpg", "jpeg", "jfif"], "image/jpeg"),
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "jpg" && to == "bmp"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Bmp, options)
    }
}
