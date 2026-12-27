//! Converter logic: ICO -> PNG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct IcoToPng;

impl ConversionEngine for IcoToPng {
    fn name(&self) -> &str { "ico_to_png" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ico", "Icon (ICO)", &["ico"], "image/x-icon"),
            img_format("png", "PNG Image", &["png"], "image/png"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ico" && to == "png"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Png, options)
    }
}
