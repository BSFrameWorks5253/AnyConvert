# AnyConvert Run Scripts

Scripts to run **AnyConvert** in development (`Debug`) or production (`Release`) mode.

## Prerequisites

- **.NET 10 SDK** (`10.0.100` or newer feature band, per `global.json`)

## Windows (PowerShell)

### Development mode
```powershell
# Run desktop app in Debug mode (with Avalonia DevTools enabled)
.\scripts\dev.ps1

# Hot-reload watch mode
.\scripts\dev.ps1 -Watch

# Skip NuGet restore
.\scripts\dev.ps1 -NoRestore

# Run the CLI in Debug mode
.\scripts\dev.ps1 -Cli -- --help
```

### Production mode
```powershell
# Publish Release build to publish\prod\<rid>\ and launch it
.\scripts\prod.ps1

# Self-contained production build (bundles the .NET runtime)
.\scripts\prod.ps1 -SelfContained

# Publish only (do not launch)
.\scripts\prod.ps1 -BuildOnly

# Launch previously published production build without rebuilding
.\scripts\prod.ps1 -NoBuild

# Specify a target Runtime Identifier
.\scripts\prod.ps1 -Runtime win-arm64 -BuildOnly
```

## Linux / macOS (Bash)

```bash
chmod +x scripts/dev.sh scripts/prod.sh

# Development mode
./scripts/dev.sh
./scripts/dev.sh --watch
./scripts/dev.sh --cli -- --help

# Production mode
./scripts/prod.sh
./scripts/prod.sh --self-contained
./scripts/prod.sh --build-only
./scripts/prod.sh --no-build
```

## Release & GitHub Auto-Upload
```powershell
# Opens a popup dialog showing the auto-incremented next version (+1 patch) or custom version,
# builds Releases\AnyConvert-V_<version>.exe, and uploads it as a new GitHub Release using .env
.\scripts\release.ps1

# Build only (no GitHub upload) with a specific version
.\scripts\release.ps1 -Version 0.0.1 -NoUpload
```

## Related packaging scripts

For installers, portable bundles, engine downloads, and signing, see the `build/` folder.
