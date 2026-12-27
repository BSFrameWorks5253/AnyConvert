//! Converter logic: TSV -> TOML.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TsvToToml;

impl ConversionEngine for TsvToToml {
    fn name(&self) -> &str { "tsv_to_toml" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("tsv", "TSV", &["tsv"], "text/tab-separated-values"),
            data_format("toml", "TOML", &["toml"], "application/toml"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tsv" && to == "toml"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "tsv", "toml", options.pretty)
    }
}
