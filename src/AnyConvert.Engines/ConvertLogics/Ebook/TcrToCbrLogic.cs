using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → CBR.</summary>
public sealed class TcrToCbrLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to CBR";
}
