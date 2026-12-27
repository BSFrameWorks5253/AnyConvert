using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → EPUB.</summary>
public sealed class CbrToEpubLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to EPUB";
}
