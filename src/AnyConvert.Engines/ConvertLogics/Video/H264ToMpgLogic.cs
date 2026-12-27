using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → MPEG.</summary>
public sealed class H264ToMpgLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to MPEG";
}
