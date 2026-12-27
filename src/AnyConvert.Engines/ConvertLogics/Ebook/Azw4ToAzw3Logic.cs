using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW4 → AZW3.</summary>
public sealed class Azw4ToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "azw4";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW4 to AZW3";
}
