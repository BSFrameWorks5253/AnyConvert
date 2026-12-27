//! Converter logic: CSV -> MD.

use super::common::{convert_data, data_format, md_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct CsvToMd;

impl ConversionEngine for CsvToMd {
    fn name(&self) -> &str { "csv_to_md" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("csv", "CSV", &["csv"], "text/csv"),
            md_format(),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "csv" && to == "md"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "csv", "md", options.pretty)
    }
}
