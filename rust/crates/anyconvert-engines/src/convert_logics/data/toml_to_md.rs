//! Converter logic: TOML -> MD.

use super::common::{convert_data, data_format, md_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TomlToMd;

impl ConversionEngine for TomlToMd {
    fn name(&self) -> &str { "toml_to_md" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("toml", "TOML", &["toml"], "application/toml"),
            md_format(),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "toml" && to == "md"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "toml", "md", options.pretty)
    }
}
