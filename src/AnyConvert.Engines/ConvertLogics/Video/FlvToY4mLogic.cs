using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → YUV4MPEG2.</summary>
public sealed class FlvToY4mLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to YUV4MPEG2";
}
