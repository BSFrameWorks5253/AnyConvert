//! Converter logic: TGA -> ICO.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TgaToIco;

impl ConversionEngine for TgaToIco {
    fn name(&self) -> &str { "tga_to_ico" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tga" && to == "ico"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Ico, options)
    }
}
