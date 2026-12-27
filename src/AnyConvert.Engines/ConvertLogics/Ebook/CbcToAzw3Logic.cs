using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → AZW3.</summary>
public sealed class CbcToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to AZW3";
}
