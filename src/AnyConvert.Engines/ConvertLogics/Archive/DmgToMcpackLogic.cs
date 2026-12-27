using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → Minecraft pack.</summary>
public sealed class DmgToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to Minecraft pack";
}
