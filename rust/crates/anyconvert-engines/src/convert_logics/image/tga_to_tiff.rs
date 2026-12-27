//! Converter logic: TGA -> TIFF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TgaToTiff;

impl ConversionEngine for TgaToTiff {
    fn name(&self) -> &str { "tga_to_tiff" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tga" && to == "tiff"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tiff, options)
    }
}
