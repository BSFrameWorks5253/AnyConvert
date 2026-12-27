using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SCC → SRT.</summary>
public sealed class SccToSrtLogic : ConversionPairLogicBase
{
    public override string From => "scc";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SCC to SRT";
}
