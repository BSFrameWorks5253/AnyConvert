using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → RB.</summary>
public sealed class TxtzToRbLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to RB";
}
