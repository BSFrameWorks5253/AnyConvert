using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → AZW3.</summary>
public sealed class CbzToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to AZW3";
}
