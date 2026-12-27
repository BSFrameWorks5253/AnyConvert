using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → TCR.</summary>
public sealed class EpubToTcrLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to TCR";
}
