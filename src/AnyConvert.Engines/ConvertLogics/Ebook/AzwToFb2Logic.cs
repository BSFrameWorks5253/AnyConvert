using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → FB2.</summary>
public sealed class AzwToFb2Logic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to FB2";
}
