using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → MOBI.</summary>
public sealed class TxtzToMobiLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to MOBI";
}
