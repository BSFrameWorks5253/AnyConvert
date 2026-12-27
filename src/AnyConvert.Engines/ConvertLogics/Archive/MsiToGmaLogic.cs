using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → Garry's Mod addon (GMA).</summary>
public sealed class MsiToGmaLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to Garry's Mod addon (GMA)";
}
