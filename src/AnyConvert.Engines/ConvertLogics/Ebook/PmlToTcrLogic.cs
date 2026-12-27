using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → TCR.</summary>
public sealed class PmlToTcrLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to TCR";
}
