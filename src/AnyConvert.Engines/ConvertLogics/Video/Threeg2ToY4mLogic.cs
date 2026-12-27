using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → YUV4MPEG2.</summary>
public sealed class Threeg2ToY4mLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to YUV4MPEG2";
}
