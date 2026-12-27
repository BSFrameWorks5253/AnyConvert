//! Converter logic: HTML -> MD.

use super::common::text_format;
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct HtmlToMd;

impl ConversionEngine for HtmlToMd {
    fn name(&self) -> &str { "html_to_md" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            text_format("html", "HTML", &["html", "htm"], "text/html"),
            text_format("md", "Markdown", &["md", "markdown"], "text/markdown"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "html" && to == "md"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let options = _options;
        let text = std::fs::read_to_string(&job.input)?;
        let out = super::common::normalize_line_endings(text, options.line_endings.as_deref());
        std::fs::write(&job.output, out)?;
        Ok(())
    }
}
