using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW4 → FB2.</summary>
public sealed class Azw4ToFb2Logic : ConversionPairLogicBase
{
    public override string From => "azw4";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW4 to FB2";
}
