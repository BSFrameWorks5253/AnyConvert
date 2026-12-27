using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → AZW3.</summary>
public sealed class AzwToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to AZW3";
}
