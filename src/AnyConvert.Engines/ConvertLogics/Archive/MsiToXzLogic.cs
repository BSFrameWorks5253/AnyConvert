using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → XZ.</summary>
public sealed class MsiToXzLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to XZ";
}
