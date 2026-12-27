//! Converter logic: PNG -> TIFF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PngToTiff;

impl ConversionEngine for PngToTiff {
    fn name(&self) -> &str { "png_to_tiff" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("png", "PNG Image", &["png"], "image/png"),
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "png" && to == "tiff"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tiff, options)
    }
}
