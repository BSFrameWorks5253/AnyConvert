//! Converter logic: TOML -> JSON.

use super::common::{convert_data, data_format};
use anyconvert_core::{ConversionEngine, ConversionJob, ConvertOptions, ConvertResult, FormatInfo};

pub struct TomlToJson;

impl ConversionEngine for TomlToJson {
    fn name(&self) -> &str { "toml_to_json" }

    fn formats(&self) -> Vec<FormatInfo> {
        vec![
            data_format("toml", "TOML", &["toml"], "application/toml"),
            data_format("json", "JSON", &["json"], "application/json"),
        ]
    }

    fn can_convert(&self, from: &str, to: &str) -> bool {
        from == "toml" && to == "json"
    }

    fn convert(&self, job: &ConversionJob, options: &ConvertOptions) -> ConvertResult<()> {
        convert_data(&job.input, &job.output, "toml", "json", options.pretty)
    }
}
