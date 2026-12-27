using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → LRF.</summary>
public sealed class RbToLrfLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to LRF";
}
