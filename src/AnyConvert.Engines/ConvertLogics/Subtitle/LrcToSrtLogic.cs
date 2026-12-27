using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for LRC → SRT.</summary>
public sealed class LrcToSrtLogic : ConversionPairLogicBase
{
    public override string From => "lrc";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "LRC to SRT";
}
