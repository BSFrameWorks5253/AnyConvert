//! Converter logic: BMP -> PNG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct BmpToPng;

impl ConversionEngine for BmpToPng {
    fn name(&self) -> &str { "bmp_to_png" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("bmp", "Bitmap Image", &["bmp"], "image/bmp"),
            img_format("png", "PNG Image", &["png"], "image/png"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "bmp" && to == "png"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Png, options)
    }
}
