using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → YUV4MPEG2.</summary>
public sealed class AviToY4mLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to YUV4MPEG2";
}
