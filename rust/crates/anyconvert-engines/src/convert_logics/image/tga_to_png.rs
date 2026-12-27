//! Converter logic: TGA -> PNG.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct TgaToPng;

impl ConversionEngine for TgaToPng {
    fn name(&self) -> &str { "tga_to_png" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
            img_format("png", "PNG Image", &["png"], "image/png"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tga" && to == "png"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Png, options)
    }
}
