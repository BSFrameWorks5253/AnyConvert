//! Converter logic: JSON -> CSV.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct JsonToCsv;

impl ConversionEngine for JsonToCsv {
    fn name(&self) -> &str { "json_to_csv" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("json", "JSON", &["json"], "application/json"),
            data_format("csv", "CSV", &["csv"], "text/csv"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "json" && to == "csv"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "json", "csv", options.pretty)
    }
}
