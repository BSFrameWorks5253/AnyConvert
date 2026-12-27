using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MP3.</summary>
public sealed class FlvToMp3Logic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MP3";
}
