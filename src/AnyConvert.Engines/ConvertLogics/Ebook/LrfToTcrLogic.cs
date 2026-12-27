using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → TCR.</summary>
public sealed class LrfToTcrLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to TCR";
}
