//! Converter logic: TXT -> MD.

use super::common::text_format;
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TxtToMd;

impl ConversionEngine for TxtToMd {
    fn name(&self) -> &str { "txt_to_md" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            text_format("txt", "Plain Text", &["txt", "log"], "text/plain"),
            text_format("md", "Markdown", &["md", "markdown"], "text/markdown"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "txt" && to == "md"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let options = _options;
        let text = std::fs::read_to_string(&job.input)?;
        let out = super::common::normalize_line_endings(text, options.line_endings.as_deref());
        std::fs::write(&job.output, out)?;
        Ok(())
    }
}
