using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → LRF.</summary>
public sealed class Fb2ToLrfLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to LRF";
}
