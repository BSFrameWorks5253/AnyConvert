using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → PML.</summary>
public sealed class RbToPmlLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to PML";
}
