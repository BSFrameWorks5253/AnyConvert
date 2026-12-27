using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → PML.</summary>
public sealed class LrfToPmlLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to PML";
}
