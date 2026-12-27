using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → TCR.</summary>
public sealed class CbrToTcrLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to TCR";
}
