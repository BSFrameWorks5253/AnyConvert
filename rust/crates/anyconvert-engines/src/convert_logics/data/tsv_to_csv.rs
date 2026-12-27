//! Converter logic: TSV -> CSV.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TsvToCsv;

impl ConversionEngine for TsvToCsv {
    fn name(&self) -> &str { "tsv_to_csv" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("tsv", "TSV", &["tsv"], "text/tab-separated-values"),
            data_format("csv", "CSV", &["csv"], "text/csv"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tsv" && to == "csv"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "tsv", "csv", options.pretty)
    }
}
