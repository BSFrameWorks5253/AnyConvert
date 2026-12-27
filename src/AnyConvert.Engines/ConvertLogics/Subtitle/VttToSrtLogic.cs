using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for WebVTT → SRT.</summary>
public sealed class VttToSrtLogic : ConversionPairLogicBase
{
    public override string From => "vtt";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "WebVTT to SRT";
}
