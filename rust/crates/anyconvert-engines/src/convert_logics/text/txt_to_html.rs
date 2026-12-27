//! Converter logic: TXT -> HTML.

use super::common::text_format;
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TxtToHtml;

impl ConversionEngine for TxtToHtml {
    fn name(&self) -> &str { "txt_to_html" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            text_format("txt", "Plain Text", &["txt", "log"], "text/plain"),
            text_format("html", "HTML", &["html", "htm"], "text/html"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "txt" && to == "html"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let options = _options;
        let text = std::fs::read_to_string(&job.input)?;
        let title = job.input.file_stem().and_then(|s| s.to_str()).unwrap_or("Document");
        std::fs::write(&job.output, super::common::wrap_pre_html(title, &text))?;
        Ok(())
    }
}
