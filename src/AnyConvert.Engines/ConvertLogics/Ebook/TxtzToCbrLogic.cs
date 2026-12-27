using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → CBR.</summary>
public sealed class TxtzToCbrLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to CBR";
}
