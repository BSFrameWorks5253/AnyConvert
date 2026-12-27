using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SCC → TTML.</summary>
public sealed class SccToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "scc";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SCC to TTML";
}
