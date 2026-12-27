#!/bin/sh
set -eu

data_dir=${XDG_DATA_HOME:-"$HOME/.local/share"}
# A relative XDG_DATA_HOME is invalid (XDG spec); AnyConvert ignores it too (#2125).
case $data_dir in /*) ;; *) data_dir="$HOME/.local/share" ;; esac
install_dir="$data_dir/anyconvert/application"
desktop_file="$data_dir/applications/com.anyconvert.app.desktop"
gnome_extension_id="anyconvert-donut@anyconvert.sh"
gnome_extension_dir="$data_dir/gnome-shell/extensions/$gnome_extension_id"
python3 - "$data_dir" "$install_dir" <<'PY'
import pathlib
import sys

root, target = map(pathlib.Path, sys.argv[1:])
expected = root.resolve() / 'anyconvert' / 'application'
if target.is_symlink() or target.resolve() != expected:
    raise SystemExit('Refusing to remove an installation outside its expected directory.')
if (target / '.anyconvert-package').read_text(encoding='utf-8').strip() != 'com.anyconvert.app':
    raise SystemExit('The directory is not an installation created by AnyConvert.')
PY
"$install_dir/AnyConvert" --uninstall-cleanup
if [ -f "$gnome_extension_dir/.anyconvert-package" ] && [ "$(cat "$gnome_extension_dir/.anyconvert-package")" = 'com.anyconvert.app' ]; then
    if command -v gnome-extensions >/dev/null 2>&1; then
        gnome-extensions disable "$gnome_extension_id" >/dev/null 2>&1 || true
    fi
    rm -rf -- "$gnome_extension_dir"
fi
if [ -L "$HOME/.local/bin/anyconvert" ] && [ "$(readlink "$HOME/.local/bin/anyconvert")" = "$install_dir/anyconvert-cli" ]; then
    rm -- "$HOME/.local/bin/anyconvert"
fi
if [ -f "$desktop_file" ] && grep -q '^X-AnyConvert-Managed=true$' "$desktop_file"; then
    rm -- "$desktop_file"
fi
rm -rf -- "$install_dir"
printf '%s\n' 'AnyConvert was removed. Your settings and conversion results were kept.'
