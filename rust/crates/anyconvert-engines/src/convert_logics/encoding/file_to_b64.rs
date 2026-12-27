//! Converter logic: Any file -> Base64.

use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatCategory, FormatInfo};
use base64::Engine as _;

pub struct FileToB64;

impl ConversionEngine for FileToB64 {
    fn name(&self) -> &str { "file_to_b64" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![FormatInfo {
            id: "b64".into(),
            name: "Base64".into(),
            category: FormatCategory::Encoding,
            extensions: vec!["b64".into(), "base64".into()],
            mime: "text/plain".into(),
            can_read: true,
            can_write: true,
        }]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from != "dir" && to == "b64"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let bytes = std::fs::read(&job.input)?;
        std::fs::write(&job.output, base64::engine::general_purpose::STANDARD.encode(bytes))?;
        Ok(())
    }
}
