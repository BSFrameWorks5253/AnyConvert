//! Converter logic: JSON -> TSV.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct JsonToTsv;

impl ConversionEngine for JsonToTsv {
    fn name(&self) -> &str { "json_to_tsv" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("json", "JSON", &["json"], "application/json"),
            data_format("tsv", "TSV", &["tsv"], "text/tab-separated-values"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "json" && to == "tsv"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "json", "tsv", options.pretty)
    }
}
