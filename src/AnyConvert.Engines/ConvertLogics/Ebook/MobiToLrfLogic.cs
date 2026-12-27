using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → LRF.</summary>
public sealed class MobiToLrfLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to LRF";
}
