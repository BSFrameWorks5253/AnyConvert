using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → TCR.</summary>
public sealed class PrcToTcrLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to TCR";
}
