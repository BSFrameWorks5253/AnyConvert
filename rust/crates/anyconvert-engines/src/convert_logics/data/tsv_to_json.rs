//! Converter logic: TSV -> JSON.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TsvToJson;

impl ConversionEngine for TsvToJson {
    fn name(&self) -> &str { "tsv_to_json" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("tsv", "TSV", &["tsv"], "text/tab-separated-values"),
            data_format("json", "JSON", &["json"], "application/json"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tsv" && to == "json"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "tsv", "json", options.pretty)
    }
}
