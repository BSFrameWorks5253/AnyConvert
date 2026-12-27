using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → TXTZ.</summary>
public sealed class AzwToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to TXTZ";
}
