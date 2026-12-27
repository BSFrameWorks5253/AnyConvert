using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CB7 → AZW3.</summary>
public sealed class Cb7ToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "cb7";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CB7 to AZW3";
}
