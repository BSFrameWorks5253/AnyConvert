using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → Garry's Mod addon (GMA).</summary>
public sealed class SplitToGmaLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to Garry's Mod addon (GMA)";
}
