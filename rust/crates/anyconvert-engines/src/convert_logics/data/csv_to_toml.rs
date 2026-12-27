//! Converter logic: CSV -> TOML.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct CsvToToml;

impl ConversionEngine for CsvToToml {
    fn name(&self) -> &str { "csv_to_toml" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("csv", "CSV", &["csv"], "text/csv"),
            data_format("toml", "TOML", &["toml"], "application/toml"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "csv" && to == "toml"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "csv", "toml", options.pretty)
    }
}
