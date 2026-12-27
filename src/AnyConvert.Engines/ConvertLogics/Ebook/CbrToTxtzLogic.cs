using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → TXTZ.</summary>
public sealed class CbrToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to TXTZ";
}
