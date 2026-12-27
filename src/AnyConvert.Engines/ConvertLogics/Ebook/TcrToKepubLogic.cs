using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → KEPUB.</summary>
public sealed class TcrToKepubLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to KEPUB";
}
