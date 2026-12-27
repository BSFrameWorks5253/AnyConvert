//! Converter logic: Any file -> Hexadecimal.

use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatCategory, FormatInfo};

pub struct FileToHex;

impl ConversionEngine for FileToHex {
    fn name(&self) -> &str { "file_to_hex" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![FormatInfo {
            id: "hex".into(),
            name: "Hexadecimal".into(),
            category: FormatCategory::Encoding,
            extensions: vec!["hex".into()],
            mime: "text/plain".into(),
            can_read: true,
            can_write: true,
        }]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from != "dir" && to == "hex"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let bytes = std::fs::read(&job.input)?;
        std::fs::write(&job.output, hex::encode(bytes))?;
        Ok(())
    }
}
