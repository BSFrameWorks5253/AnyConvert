//! Converter logic: TOML -> TSV.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TomlToTsv;

impl ConversionEngine for TomlToTsv {
    fn name(&self) -> &str { "toml_to_tsv" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("toml", "TOML", &["toml"], "application/toml"),
            data_format("tsv", "TSV", &["tsv"], "text/tab-separated-values"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "toml" && to == "tsv"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "toml", "tsv", options.pretty)
    }
}
