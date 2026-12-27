using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MP4.</summary>
public sealed class FlvToMp4Logic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MP4";
}
