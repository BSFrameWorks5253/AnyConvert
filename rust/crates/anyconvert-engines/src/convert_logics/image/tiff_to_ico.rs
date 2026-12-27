//! Converter logic: TIFF -> ICO.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TiffToIco;

impl ConversionEngine for TiffToIco {
    fn name(&self) -> &str { "tiff_to_ico" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tiff", "TIFF Image", &["tiff", "tif"], "image/tiff"),
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tiff" && to == "ico"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Ico, options)
    }
}
