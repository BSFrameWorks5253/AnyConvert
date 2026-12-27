using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → YUV4MPEG2.</summary>
public sealed class H265ToY4mLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to YUV4MPEG2";
}
