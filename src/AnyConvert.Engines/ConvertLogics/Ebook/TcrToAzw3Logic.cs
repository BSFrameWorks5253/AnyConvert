using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → AZW3.</summary>
public sealed class TcrToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to AZW3";
}
