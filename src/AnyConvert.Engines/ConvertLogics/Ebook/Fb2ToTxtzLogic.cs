using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → TXTZ.</summary>
public sealed class Fb2ToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to TXTZ";
}
