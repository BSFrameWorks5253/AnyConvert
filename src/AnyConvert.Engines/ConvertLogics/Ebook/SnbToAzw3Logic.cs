using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → AZW3.</summary>
public sealed class SnbToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to AZW3";
}
