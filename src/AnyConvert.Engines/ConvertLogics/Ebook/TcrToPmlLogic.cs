using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → PML.</summary>
public sealed class TcrToPmlLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to PML";
}
