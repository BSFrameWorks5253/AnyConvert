using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → MPEG.</summary>
public sealed class Y4mToMpgLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to MPEG";
}
