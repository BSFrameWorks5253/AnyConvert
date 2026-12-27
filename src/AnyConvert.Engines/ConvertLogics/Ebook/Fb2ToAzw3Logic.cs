using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → AZW3.</summary>
public sealed class Fb2ToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to AZW3";
}
