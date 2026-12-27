use anyconvert_core::{FormatCategory, FormatInfo};

pub fn text_format(id: &str, name: &str, exts: &[&str], mime: &str) -> FormatInfo {
    FormatInfo {
        id: id.into(),
        name: name.into(),
        category: FormatCategory::Text,
        extensions: exts.iter().map(|s| (*s).into()).collect(),
        mime: mime.into(),
        can_read: true,
        can_write: true,
    }
}

pub fn normalize_line_endings(mut text: String, le: Option<&str>) -> String {
    if let Some(le) = le {
        let norm = text.replace("\r\n", "\n");
        text = match le.to_lowercase().as_str() {
            "crlf" => norm.replace('\n', "\r\n"),
            _ => norm,
        };
    }
    text
}

pub fn wrap_pre_html(title: &str, text: &str) -> String {
    let escaped = text.replace('&', "&amp;").replace('<', "&lt;").replace('>', "&gt;");
    format!(
        "<!doctype html>\n<html lang=\"en\">\n<head><meta charset=\"utf-8\"><title>{title}</title></head>\n<body><pre style=\"font-family:system-ui,sans-serif;white-space:pre-wrap\">{escaped}</pre></body>\n</html>\n"
    )
}
