using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → Garry's Mod addon (GMA).</summary>
public sealed class DmgToGmaLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to Garry's Mod addon (GMA)";
}
