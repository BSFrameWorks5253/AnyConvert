using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → EPUB.</summary>
public sealed class CbzToEpubLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to EPUB";
}
