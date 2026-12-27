//! Converter logic: JSON -> MD.

use super::common::{convert_data, data_format, md_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct JsonToMd;

impl ConversionEngine for JsonToMd {
    fn name(&self) -> &str { "json_to_md" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("json", "JSON", &["json"], "application/json"),
            md_format(),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "json" && to == "md"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "json", "md", options.pretty)
    }
}
