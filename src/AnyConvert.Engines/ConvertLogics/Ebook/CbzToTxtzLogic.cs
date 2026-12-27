using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → TXTZ.</summary>
public sealed class CbzToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to TXTZ";
}
