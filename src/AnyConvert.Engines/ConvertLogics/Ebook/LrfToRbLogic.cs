using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → RB.</summary>
public sealed class LrfToRbLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to RB";
}
