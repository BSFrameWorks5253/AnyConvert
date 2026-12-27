using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → BZ2.</summary>
public sealed class SplitToBz2Logic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to BZ2";
}
