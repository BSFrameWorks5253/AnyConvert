using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → TXTZ.</summary>
public sealed class EpubToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to TXTZ";
}
