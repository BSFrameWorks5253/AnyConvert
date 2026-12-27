using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → LRF.</summary>
public sealed class AzwToLrfLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to LRF";
}
