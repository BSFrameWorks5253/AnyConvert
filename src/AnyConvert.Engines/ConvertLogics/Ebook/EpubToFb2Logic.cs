using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → FB2.</summary>
public sealed class EpubToFb2Logic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to FB2";
}
