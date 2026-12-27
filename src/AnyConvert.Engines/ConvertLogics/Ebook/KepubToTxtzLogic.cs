using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → TXTZ.</summary>
public sealed class KepubToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to TXTZ";
}
