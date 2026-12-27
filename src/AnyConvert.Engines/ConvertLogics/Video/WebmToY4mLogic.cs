using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → YUV4MPEG2.</summary>
public sealed class WebmToY4mLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to YUV4MPEG2";
}
