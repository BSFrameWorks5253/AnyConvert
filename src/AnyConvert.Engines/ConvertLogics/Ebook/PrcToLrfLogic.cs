using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → LRF.</summary>
public sealed class PrcToLrfLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to LRF";
}
