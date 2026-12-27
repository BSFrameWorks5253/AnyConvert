//! Converter logic: JSON -> TOML.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct JsonToToml;

impl ConversionEngine for JsonToToml {
    fn name(&self) -> &str { "json_to_toml" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("json", "JSON", &["json"], "application/json"),
            data_format("toml", "TOML", &["toml"], "application/toml"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "json" && to == "toml"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "json", "toml", options.pretty)
    }
}
