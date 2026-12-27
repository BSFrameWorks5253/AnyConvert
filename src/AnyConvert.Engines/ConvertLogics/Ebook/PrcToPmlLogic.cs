using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → PML.</summary>
public sealed class PrcToPmlLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to PML";
}
