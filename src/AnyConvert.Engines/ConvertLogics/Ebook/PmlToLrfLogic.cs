using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → LRF.</summary>
public sealed class PmlToLrfLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to LRF";
}
