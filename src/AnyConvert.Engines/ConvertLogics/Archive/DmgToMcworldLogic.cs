using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → Minecraft world.</summary>
public sealed class DmgToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to Minecraft world";
}
