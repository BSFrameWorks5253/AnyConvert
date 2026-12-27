using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → Minecraft world.</summary>
public sealed class MsiToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to Minecraft world";
}
