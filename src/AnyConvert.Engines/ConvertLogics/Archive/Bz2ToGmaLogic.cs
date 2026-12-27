using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → Garry's Mod addon (GMA).</summary>
public sealed class Bz2ToGmaLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to Garry's Mod addon (GMA)";
}
