//! Converter logic: WEBP -> PPM.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct WebpToPpm;

impl ConversionEngine for WebpToPpm {
    fn name(&self) -> &str { "webp_to_ppm" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("webp", "WebP Image", &["webp"], "image/webp"),
            img_format("ppm", "PNM / PPM Image", &["ppm", "pgm", "pbm", "pnm"], "image/x-portable-anymap"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "webp" && to == "ppm"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Pnm, options)
    }
}
