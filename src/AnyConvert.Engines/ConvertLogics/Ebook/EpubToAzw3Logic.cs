using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → AZW3.</summary>
public sealed class EpubToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to AZW3";
}
