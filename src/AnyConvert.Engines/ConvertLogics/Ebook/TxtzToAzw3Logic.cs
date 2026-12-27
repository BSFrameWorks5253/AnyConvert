using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → AZW3.</summary>
public sealed class TxtzToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to AZW3";
}
