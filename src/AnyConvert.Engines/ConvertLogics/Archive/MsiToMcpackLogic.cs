using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → Minecraft pack.</summary>
public sealed class MsiToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to Minecraft pack";
}
