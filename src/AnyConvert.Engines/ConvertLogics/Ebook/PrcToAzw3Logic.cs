using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → AZW3.</summary>
public sealed class PrcToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to AZW3";
}
