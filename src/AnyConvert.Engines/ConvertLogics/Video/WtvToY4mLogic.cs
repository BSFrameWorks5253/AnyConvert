using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → YUV4MPEG2.</summary>
public sealed class WtvToY4mLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to YUV4MPEG2";
}
