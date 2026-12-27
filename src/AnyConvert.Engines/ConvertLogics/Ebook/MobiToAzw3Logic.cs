using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → AZW3.</summary>
public sealed class MobiToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to AZW3";
}
