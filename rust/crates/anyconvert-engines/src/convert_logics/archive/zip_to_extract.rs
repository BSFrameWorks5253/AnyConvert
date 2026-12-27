//! Converter logic: ZIP archive -> extracted folder.

use anyconvert_core::{ConversionEngine, ConversionJob, ConvertError, ConvertOptions, ConvertResult, FormatCategory, FormatInfo};
use std::fs::{self, File};
use std::io;
use zip::ZipArchive;

pub struct ZipToExtract;

impl ConversionEngine for ZipToExtract {
    fn name(&self) -> &str { "zip_to_extract" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![FormatInfo {
            id: "extract".into(),
            name: "Extract Folder".into(),
            category: FormatCategory::Archive,
            extensions: vec!["extract".into()],
            mime: "inode/directory".into(),
            can_read: false,
            can_write: true,
        }]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "zip" && to == "extract"
    }

    fn convert(&self, job: &ConversionJob, _options: &ConvertOptions) -> ConvertResult<()> {
        let file = File::open(&job.input)?;
        let mut archive = ZipArchive::new(file)
            .map_err(|e| ConvertError::Engine(format!("invalid zip archive: {e}")))?;
        fs::create_dir_all(&job.output)?;

        for i in 0..archive.len() {
            let mut entry = archive.by_index(i)
                .map_err(|e| ConvertError::Engine(format!("zip entry error: {e}")))?;
            let Some(safe_path) = entry.enclosed_name().map(|p| p.to_path_buf()) else {
                continue;
            };
            let out_path = job.output.join(safe_path);
            if entry.is_dir() {
                fs::create_dir_all(&out_path)?;
            } else {
                if let Some(parent) = out_path.parent() {
                    fs::create_dir_all(parent)?;
                }
                let mut out_file = File::create(&out_path)?;
                io::copy(&mut entry, &mut out_file)?;
            }
        }
        Ok(())
    }
}
