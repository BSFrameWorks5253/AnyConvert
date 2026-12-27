using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → AZW3.</summary>
public sealed class LrfToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to AZW3";
}
