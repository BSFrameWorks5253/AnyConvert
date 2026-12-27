using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → FB2.</summary>
public sealed class LrfToFb2Logic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to FB2";
}
