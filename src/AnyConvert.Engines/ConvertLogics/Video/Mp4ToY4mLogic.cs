using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → YUV4MPEG2.</summary>
public sealed class Mp4ToY4mLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to YUV4MPEG2";
}
