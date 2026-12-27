using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → Garry's Mod addon (GMA).</summary>
public sealed class ZxpToGmaLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to Garry's Mod addon (GMA)";
}
