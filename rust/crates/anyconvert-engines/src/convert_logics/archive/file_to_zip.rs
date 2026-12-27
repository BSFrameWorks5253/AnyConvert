//! Converter logic: Any file or folder -> ZIP archive.

use anyconvert_core::{ConversionEngine, ConversionJob, ConvertError, ConvertOptions, ConvertResult, FormatCategory, FormatInfo};
use std::fs::{self, File};
use std::io::Write;
use walkdir::WalkDir;
use zip::write::SimpleFileOptions;
use zip::{CompressionMethod, ZipWriter};

pub struct FileToZip;

impl ConversionEngine for FileToZip {
    fn name(&self) -> &str { "file_to_zip" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![FormatInfo {
            id: "zip".into(),
            name: "ZIP Archive".into(),
            category: FormatCategory::Archive,
            extensions: vec!["zip".into()],
            mime: "application/zip".into(),
            can_read: true,
            can_write: true,
        }]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        to == "zip" && from != "zip"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let file = File::create(&job.output)?;
        let mut zip = ZipWriter::new(file);
        let opts = SimpleFileOptions::default().compression_method(CompressionMethod::Deflated);

        if job.input.is_file() {
            let name = job.input.file_name().and_then(|s| s.to_str()).unwrap_or("file");
            zip.start_file(name, opts).map_err(|e| ConvertError::Engine(format!("zip error: {e}")))?;
            zip.write_all(&fs::read(&job.input)?)?;
        } else {
            for entry in WalkDir::new(&job.input) {
                let entry = entry.map_err(|e| ConvertError::Engine(format!("walk error: {e}")))?;
                let path = entry.path();
                if path.is_file() {
                    let rel = path.strip_prefix(&job.input).map_err(|e| ConvertError::Engine(e.to_string()))?;
                    zip.start_file(rel.to_string_lossy().replace('\\', "/"), opts)
                        .map_err(|e| ConvertError::Engine(format!("zip error: {e}")))?;
                    zip.write_all(&fs::read(path)?)?;
                }
            }
        }
        zip.finish().map_err(|e| ConvertError::Engine(format!("zip finish error: {e}")))?;
        Ok(())
    }
}
