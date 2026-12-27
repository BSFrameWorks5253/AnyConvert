using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → Minecraft add-on.</summary>
public sealed class DmgToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to Minecraft add-on";
}
