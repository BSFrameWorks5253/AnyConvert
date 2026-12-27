using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → KEPUB.</summary>
public sealed class EpubToKepubLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to KEPUB";
}
