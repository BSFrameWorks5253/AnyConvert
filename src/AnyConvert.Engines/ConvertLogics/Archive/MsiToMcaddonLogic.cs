using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → Minecraft add-on.</summary>
public sealed class MsiToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to Minecraft add-on";
}
