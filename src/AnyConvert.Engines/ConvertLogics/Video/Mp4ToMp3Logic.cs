using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → MP3.</summary>
public sealed class Mp4ToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to MP3";
}
