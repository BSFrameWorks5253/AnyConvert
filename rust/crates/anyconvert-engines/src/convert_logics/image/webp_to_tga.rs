//! Converter logic: WEBP -> TGA.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct WebpToTga;

impl ConversionEngine for WebpToTga {
    fn name(&self) -> &str { "webp_to_tga" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("webp", "WebP Image", &["webp"], "image/webp"),
            img_format("tga", "TGA Image", &["tga"], "image/x-targa"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "webp" && to == "tga"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Tga, options)
    }
}
