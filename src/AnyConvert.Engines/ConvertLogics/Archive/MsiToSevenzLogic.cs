using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → 7Z.</summary>
public sealed class MsiToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to 7Z";
}
