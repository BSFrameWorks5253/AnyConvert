using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → AZW3.</summary>
public sealed class CbtToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to AZW3";
}
