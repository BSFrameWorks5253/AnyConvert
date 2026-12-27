using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SCC → WebVTT.</summary>
public sealed class SccToVttLogic : ConversionPairLogicBase
{
    public override string From => "scc";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SCC to WebVTT";
}
