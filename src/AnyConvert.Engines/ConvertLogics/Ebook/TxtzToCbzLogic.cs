using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → CBZ.</summary>
public sealed class TxtzToCbzLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to CBZ";
}
