//! Converter logic: TOML -> CSV.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TomlToCsv;

impl ConversionEngine for TomlToCsv {
    fn name(&self) -> &str { "toml_to_csv" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("toml", "TOML", &["toml"], "application/toml"),
            data_format("csv", "CSV", &["csv"], "text/csv"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "toml" && to == "csv"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "toml", "csv", options.pretty)
    }
}
