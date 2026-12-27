using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → EPUB.</summary>
public sealed class TcrToEpubLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to EPUB";
}
