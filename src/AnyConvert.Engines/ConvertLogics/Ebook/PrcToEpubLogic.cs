using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → EPUB.</summary>
public sealed class PrcToEpubLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to EPUB";
}
