using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → ZIP.</summary>
public sealed class SplitToZipLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to ZIP";
}
