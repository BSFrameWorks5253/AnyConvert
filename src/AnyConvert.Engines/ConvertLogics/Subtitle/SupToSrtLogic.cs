using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for Blu-ray subtitles (SUP) → SRT.</summary>
public sealed class SupToSrtLogic : ConversionPairLogicBase
{
    public override string From => "sup";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "Blu-ray subtitles (SUP) to SRT";
}
