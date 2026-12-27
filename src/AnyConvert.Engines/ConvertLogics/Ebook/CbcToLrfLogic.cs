using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → LRF.</summary>
public sealed class CbcToLrfLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to LRF";
}
