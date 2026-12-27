using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → KEPUB.</summary>
public sealed class CbrToKepubLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to KEPUB";
}
