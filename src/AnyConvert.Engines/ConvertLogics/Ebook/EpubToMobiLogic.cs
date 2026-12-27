using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → MOBI.</summary>
public sealed class EpubToMobiLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to MOBI";
}
