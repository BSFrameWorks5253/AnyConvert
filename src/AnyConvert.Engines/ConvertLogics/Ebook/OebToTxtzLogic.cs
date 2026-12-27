using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → TXTZ.</summary>
public sealed class OebToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to TXTZ";
}
