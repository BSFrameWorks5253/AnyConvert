using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → YUV4MPEG2.</summary>
public sealed class H264ToY4mLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to YUV4MPEG2";
}
