using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → TXTZ.</summary>
public sealed class MobiToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to TXTZ";
}
