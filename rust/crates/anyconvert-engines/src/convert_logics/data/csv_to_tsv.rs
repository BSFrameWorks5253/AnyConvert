//! Converter logic: CSV -> TSV.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct CsvToTsv;

impl ConversionEngine for CsvToTsv {
    fn name(&self) -> &str { "csv_to_tsv" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("csv", "CSV", &["csv"], "text/csv"),
            data_format("tsv", "TSV", &["tsv"], "text/tab-separated-values"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "csv" && to == "tsv"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "csv", "tsv", options.pretty)
    }
}
