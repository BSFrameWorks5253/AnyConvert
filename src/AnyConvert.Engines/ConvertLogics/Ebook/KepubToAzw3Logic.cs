using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → AZW3.</summary>
public sealed class KepubToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to AZW3";
}
