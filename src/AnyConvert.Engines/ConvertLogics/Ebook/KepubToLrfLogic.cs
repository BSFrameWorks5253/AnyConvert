using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → LRF.</summary>
public sealed class KepubToLrfLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to LRF";
}
