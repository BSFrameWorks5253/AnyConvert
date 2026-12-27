using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → YUV4MPEG2.</summary>
public sealed class MpgToY4mLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to YUV4MPEG2";
}
