//! Converter logic: PPM -> GIF.

use super::common::{convert_image, img_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};
use image::ImageFormat;

pub struct PpmToGif;

impl ConversionEngine for PpmToGif {
    fn name(&self) -> &str { "ppm_to_gif" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            img_format("ppm", "PNM / PPM Image", &["ppm", "pgm", "pbm", "pnm"], "image/x-portable-anymap"),
            img_format("gif", "GIF Image", &["gif"], "image/gif"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "ppm" && to == "gif"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_image(&job.input, &job.output, ImageFormat::Gif, options)
    }
}
