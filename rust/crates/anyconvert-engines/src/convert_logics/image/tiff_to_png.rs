//! Converter logic: TIFF -> PNG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TiffToPng;

impl ConversionEngine for TiffToPng {
    fn name(&self) -> &str { "tiff_to_png" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
            img_format("png", "PNG Image", &["png"], "image/png"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tiff" && to == "png"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Png, options)
    }
}
