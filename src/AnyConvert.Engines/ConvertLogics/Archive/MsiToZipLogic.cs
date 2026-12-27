using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → ZIP.</summary>
public sealed class MsiToZipLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to ZIP";
}
