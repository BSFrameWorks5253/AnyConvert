using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → AZW3.</summary>
public sealed class ChmToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to AZW3";
}
