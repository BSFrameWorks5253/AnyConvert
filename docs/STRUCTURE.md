# AnyConvert Project Structure

This guide maps each architectural role to its exact location in the solution while keeping all existing `.NET 10` / Avalonia projects intact.

| Role | Location | Description |
| :--- | :--- | :--- |
| **Convert Logics (per format pair)** | `src/AnyConvert.Engines/ConvertLogics/<Category>/` | Dedicated script file for each conversion pair (e.g. `PngToJpgLogic.cs`, `JpgToPngLogic.cs`, `DocxToPdfLogic.cs`, `PdfToDocxLogic.cs`, `Mp4ToMp3Logic.cs`), inheriting from `ConversionPairLogicBase` and discoverable via `ConvertLogicsRegistry`. |
| **Conversion Engines** | `src/AnyConvert.Engines/<Engine>/` | Underlying engine implementations (`Magick`, `Office`, `Pdf`, `Media`, `Archives`, `Ebooks`, `Cad`, `Geo`, `Hwp`, `Models3D`, `Vector`, etc.) implementing `IConverter`. |
| **Models** | `src/AnyConvert.Core/Formats/`, `Presets/`, `Settings/`, `History/`, `Profiles/`, `Gallery/` | Core data models, format definitions (`FormatRegistry`), preset schemas, and settings models. |
| **Logics (Core / Business)** | `src/AnyConvert.Core/Conversion/`, `Redaction/`, `Shrink/`, `Web/` | Routing (`RoutePlanner`), conversion contracts (`IConverter`), validation, and core business rules. |
| **Workers / Background Processing** | `src/AnyConvert.Core/Watching/`, `src/AnyConvert.Core/Conversion/` | Watch-folder monitors, background job execution, and queue coordination. |
| **Services** | `src/AnyConvert.App/Services/` | Application services (updates, preset gallery client, window management, notifications, theming, clipboard, connect server). |
| **ViewModels** | `src/AnyConvert.App/ViewModels/` | MVVM state and commands backing each page and window. |
| **Pages** | `src/AnyConvert.App/Views/Pages/` | Main app navigation pages (Home, Presets, History, Settings, etc.). |
| **Views & Controls** | `src/AnyConvert.App/Views/`, `src/AnyConvert.App/Controls/` | Windows, dialogs, popups, and reusable Avalonia UI controls. |
| **Platform Integrations** | `src/AnyConvert.Platform.Windows/`, `Linux/`, `MacOS/` | OS-specific shell integration, clipboard, triggers, and installer helpers. |
| **CLI** | `src/AnyConvert.Cli/` | Command-line interface entrypoint. |
| **Setup / Installer** | `src/AnyConvert.Setup/`, `installer/` | Installer UI, packaging scripts, and OS integration assets. |
| **Tests** | `tests/AnyConvert.*.Tests/` | Unit and integration test suites per project. |

## Adding or Customizing a Conversion Pair

Each format pair under `src/AnyConvert.Engines/ConvertLogics/<Category>/` inherits from `ConversionPairLogicBase` (in `IConversionPairLogic.cs`):

- By default, it normalizes `From` / `To` and delegates to the selected `IConverter` engine.
- To add pair-specific pre- or post-processing (for example, custom flags for `DocxToPdfLogic` or `PngToJpgLogic`), override `ConvertAsync(...)` in that pair's file.
- `ConvertLogicsRegistry` discovers all pair scripts automatically via assembly scanning:
  - `ConvertLogicsRegistry.Find("png", "jpg")`
  - `ConvertLogicsRegistry.ForCategory(FormatCategory.Image)`
  - `ConvertLogicsRegistry.Count`
