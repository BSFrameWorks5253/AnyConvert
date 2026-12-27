//! Converter logic: Any file -> SHA-256 checksum report.

use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatCategory, FormatInfo};
use sha2::{Digest, Sha256};

pub struct FileToSha256;

impl ConversionEngine for FileToSha256 {
    fn name(&self) -> &str { "file_to_sha256" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![FormatInfo {
            id: "sha256".into(),
            name: "SHA-256 Checksum".into(),
            category: FormatCategory::Checksum,
            extensions: vec!["sha256".into()],
            mime: "text/plain".into(),
            can_read: false,
            can_write: true,
        }]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from != "dir" && to == "sha256"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let bytes = std::fs::read(&job.input)?;
        let hash = hex::encode(Sha256::digest(&bytes));
        let name = job.input.file_name().and_then(|s| s.to_str()).unwrap_or("file");
        std::fs::write(&job.output, format!("{hash}  {name}\n"))?;
        Ok(())
    }
}
