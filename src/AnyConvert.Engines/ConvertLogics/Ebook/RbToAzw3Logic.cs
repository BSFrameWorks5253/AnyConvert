using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → AZW3.</summary>
public sealed class RbToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to AZW3";
}
