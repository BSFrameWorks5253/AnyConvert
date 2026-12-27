using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → TCR.</summary>
public sealed class RbToTcrLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to TCR";
}
