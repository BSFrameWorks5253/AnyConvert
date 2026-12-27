//! Shared structured data parsing and serialization helpers.

use anyconvert_core::{ConvertError, ConvertResult, FormatCategory, FormatInfo};
use serde_json::{Map, Value};
use std::fs;
use std::path::Path;

pub fn data_format(id: &str, name: &str, exts: &[&str], mime: &str) -> FormatInfo {
    FormatInfo {
        id: id.into(),
        name: name.into(),
        category: FormatCategory::Data,
        extensions: exts.iter().map(|s| (*s).into()).collect(),
        mime: mime.into(),
        can_read: true,
        can_write: true,
    }
}

pub fn md_format() -> FormatInfo {
    FormatInfo {
        id: "md".into(),
        name: "Markdown".into(),
        category: FormatCategory::Text,
        extensions: vec!["md".into(), "markdown".into()],
        mime: "text/markdown".into(),
        can_read: true,
        can_write: true,
    }
}

pub fn convert_data(input: &Path, output: &Path, from: &str, to: &str, pretty: bool) -> ConvertResult<()> {
    let raw = fs::read_to_string(input)?;
    let value = parse_data(from, &raw)?;
    let out = serialize_data(to, &value, pretty)?;
    fs::write(output, out)?;
    Ok(())
}

fn parse_data(format: &str, text: &str) -> ConvertResult<Value> {
    match format {
        "json" => serde_json::from_str(text)
            .map_err(|e| ConvertError::Engine(format!("invalid JSON: {e}"))),
        "toml" => {
            let tv: toml::Value = toml::from_str(text)
                .map_err(|e| ConvertError::Engine(format!("invalid TOML: {e}")))?;
            serde_json::to_value(tv)
                .map_err(|e| ConvertError::Engine(format!("TOML conversion error: {e}")))
        }
        "csv" => parse_delimited(text, b','),
        "tsv" => parse_delimited(text, b'\t'),
        other => Err(ConvertError::Engine(format!("unsupported data input: {other}"))),
    }
}

fn parse_delimited(text: &str, delim: u8) -> ConvertResult<Value> {
    let mut rdr = csv::ReaderBuilder::new().delimiter(delim).from_reader(text.as_bytes());
    let headers = rdr.headers()
        .map_err(|e| ConvertError::Engine(format!("CSV header error: {e}")))?
        .clone();
    let mut rows = Vec::new();
    for rec in rdr.records() {
        let rec = rec.map_err(|e| ConvertError::Engine(format!("CSV row error: {e}")))?;
        let mut obj = Map::new();
        for (i, field) in rec.iter().enumerate() {
            obj.insert(headers.get(i).unwrap_or("col").to_string(), Value::String(field.to_string()));
        }
        rows.push(Value::Object(obj));
    }
    Ok(Value::Array(rows))
}

fn serialize_data(format: &str, value: &Value, pretty: bool) -> ConvertResult<String> {
    match format {
        "json" => (if pretty { serde_json::to_string_pretty(value) } else { serde_json::to_string(value) })
            .map_err(|e| ConvertError::Engine(format!("JSON encode error: {e}"))),
        "toml" => {
            let tv: toml::Value = serde_json::from_value(value.clone())
                .map_err(|e| ConvertError::Engine(format!("value cannot be represented in TOML: {e}")))?;
            (if pretty { toml::to_string_pretty(&tv) } else { toml::to_string(&tv) })
                .map_err(|e| ConvertError::Engine(format!("TOML encode error: {e}")))
        }
        "csv" => serialize_delimited(value, b','),
        "tsv" => serialize_delimited(value, b'\t'),
        "md" => Ok(serialize_markdown_table(value)),
        other => Err(ConvertError::Engine(format!("unsupported data output: {other}"))),
    }
}

fn extract_table(value: &Value) -> (Vec<String>, Vec<Vec<String>>) {
    match value {
        Value::Array(items) if !items.is_empty() => {
            let mut headers = Vec::new();
            for item in items {
                if let Value::Object(map) = item {
                    for k in map.keys() {
                        if !headers.contains(k) {
                            headers.push(k.clone());
                        }
                    }
                }
            }
            if headers.is_empty() {
                (vec!["value".into()], items.iter().map(|v| vec![value_to_cell(v)]).collect())
            } else {
                let rows = items.iter().map(|item| {
                    headers.iter().map(|h| match item {
                        Value::Object(m) => m.get(h).map(value_to_cell).unwrap_or_default(),
                        other => value_to_cell(other),
                    }).collect()
                }).collect();
                (headers, rows)
            }
        }
        Value::Object(map) => (
            vec!["key".into(), "value".into()],
            map.iter().map(|(k, v)| vec![k.clone(), value_to_cell(v)]).collect(),
        ),
        other => (vec!["value".into()], vec![vec![value_to_cell(other)]]),
    }
}

fn value_to_cell(v: &Value) -> String {
    match v {
        Value::Null => String::new(),
        Value::String(s) => s.clone(),
        Value::Bool(b) => b.to_string(),
        Value::Number(n) => n.to_string(),
        other => other.to_string(),
    }
}

fn serialize_delimited(value: &Value, delim: u8) -> ConvertResult<String> {
    let (headers, rows) = extract_table(value);
    let mut wtr = csv::WriterBuilder::new().delimiter(delim).from_writer(Vec::new());
    wtr.write_record(&headers).map_err(|e| ConvertError::Engine(format!("CSV write error: {e}")))?;
    for row in rows {
        wtr.write_record(&row).map_err(|e| ConvertError::Engine(format!("CSV write error: {e}")))?;
    }
    let bytes = wtr.into_inner().map_err(|e| ConvertError::Engine(format!("CSV flush error: {e}")))?;
    String::from_utf8(bytes).map_err(|e| ConvertError::Engine(e.to_string()))
}

fn serialize_markdown_table(value: &Value) -> String {
    let (headers, rows) = extract_table(value);
    let sep = headers.iter().map(|_| "---").collect::<Vec<_>>().join(" | ");
    let mut out = format!("| {} |\n| {} |\n", headers.join(" | "), sep);
    for row in rows {
        let escaped: Vec<String> = row.into_iter().map(|c| c.replace('|', "\\|").replace('\n', " ")).collect();
        out.push_str(&format!("| {} |\n", escaped.join(" | ")));
    }
    out
}
