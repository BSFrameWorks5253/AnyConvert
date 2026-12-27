using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → TXTZ.</summary>
public sealed class CbtToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to TXTZ";
}
