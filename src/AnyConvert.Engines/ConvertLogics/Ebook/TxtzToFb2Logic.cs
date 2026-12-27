using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → FB2.</summary>
public sealed class TxtzToFb2Logic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to FB2";
}
