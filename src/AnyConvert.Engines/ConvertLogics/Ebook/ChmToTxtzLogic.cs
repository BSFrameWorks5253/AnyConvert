using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → TXTZ.</summary>
public sealed class ChmToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to TXTZ";
}
