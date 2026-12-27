using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → TAR.BZ2.</summary>
public sealed class SplitToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to TAR.BZ2";
}
