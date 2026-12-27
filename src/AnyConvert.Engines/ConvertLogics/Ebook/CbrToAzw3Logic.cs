using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → AZW3.</summary>
public sealed class CbrToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to AZW3";
}
