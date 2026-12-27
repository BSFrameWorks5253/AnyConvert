using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for TTML → SRT.</summary>
public sealed class TtmlToSrtLogic : ConversionPairLogicBase
{
    public override string From => "ttml";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "TTML to SRT";
}
