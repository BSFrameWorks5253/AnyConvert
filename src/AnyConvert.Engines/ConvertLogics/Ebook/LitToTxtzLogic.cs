using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → TXTZ.</summary>
public sealed class LitToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to TXTZ";
}
