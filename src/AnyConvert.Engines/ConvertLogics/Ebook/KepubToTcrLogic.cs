using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → TCR.</summary>
public sealed class KepubToTcrLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to TCR";
}
