//! Converter logic: Base64 -> Plain Text / bytes.

use anyconvert_core::{ConversionEngine, ConversionJob, ConvertError, ConvertOptions, ConvertResult, FormatCategory, FormatInfo};
use base64::Engine as _;

pub struct B64ToTxt;

impl ConversionEngine for B64ToTxt {
    fn name(&self) -> &str { "b64_to_txt" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![FormatInfo {
            id: "txt".into(),
            name: "Plain Text".into(),
            category: FormatCategory::Text,
            extensions: vec!["txt".into(), "log".into()],
            mime: "text/plain".into(),
            can_read: true,
            can_write: true,
        }]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "b64" && to == "txt"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let s = std::fs::read_to_string(&job.input)?;
        let clean: String = s.chars().filter(|c| !c.is_whitespace()).collect();
        let bytes = base64::engine::general_purpose::STANDARD
            .decode(clean)
            .map_err(|e| ConvertError::Engine(format!("invalid Base64: {e}")))?;
        std::fs::write(&job.output, bytes)?;
        Ok(())
    }
}
