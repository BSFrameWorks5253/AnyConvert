using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → Garry's Mod addon (GMA).</summary>
public sealed class Tbz2ToGmaLogic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to Garry's Mod addon (GMA)";
}
