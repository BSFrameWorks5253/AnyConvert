using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → 3G2.</summary>
public sealed class Y4mToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to 3G2";
}
