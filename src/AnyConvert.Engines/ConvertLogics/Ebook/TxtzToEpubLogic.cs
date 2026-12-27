using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → EPUB.</summary>
public sealed class TxtzToEpubLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to EPUB";
}
