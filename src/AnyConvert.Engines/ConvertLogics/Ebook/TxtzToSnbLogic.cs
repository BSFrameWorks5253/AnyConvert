using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → SNB.</summary>
public sealed class TxtzToSnbLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to SNB";
}
