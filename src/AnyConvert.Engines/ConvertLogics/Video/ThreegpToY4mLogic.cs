using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → YUV4MPEG2.</summary>
public sealed class ThreegpToY4mLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to YUV4MPEG2";
}
