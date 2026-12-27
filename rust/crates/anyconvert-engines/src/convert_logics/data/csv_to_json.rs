//! Converter logic: CSV -> JSON.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct CsvToJson;

impl ConversionEngine for CsvToJson {
    fn name(&self) -> &str { "csv_to_json" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("csv", "CSV", &["csv"], "text/csv"),
            data_format("json", "JSON", &["json"], "application/json"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "csv" && to == "json"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "csv", "json", options.pretty)
    }
}
