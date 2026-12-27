//! Converter logic: TSV -> MD.

use super::common::{convert_data, data_format, md_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TsvToMd;

impl ConversionEngine for TsvToMd {
    fn name(&self) -> &str { "tsv_to_md" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("tsv", "TSV", &["tsv"], "text/tab-separated-values"),
            md_format(),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "tsv" && to == "md"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "tsv", "md", options.pretty)
    }
}
