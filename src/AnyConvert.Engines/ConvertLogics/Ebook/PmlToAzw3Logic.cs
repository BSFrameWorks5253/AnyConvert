using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → AZW3.</summary>
public sealed class PmlToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to AZW3";
}
