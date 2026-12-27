using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → EPUB.</summary>
public sealed class LrfToEpubLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to EPUB";
}
