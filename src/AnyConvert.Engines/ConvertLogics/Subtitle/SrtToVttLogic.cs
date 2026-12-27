using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SRT → WebVTT.</summary>
public sealed class SrtToVttLogic : ConversionPairLogicBase
{
    public override string From => "srt";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SRT to WebVTT";
}
