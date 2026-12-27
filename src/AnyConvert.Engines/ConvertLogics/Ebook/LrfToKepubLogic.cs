using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → KEPUB.</summary>
public sealed class LrfToKepubLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to KEPUB";
}
