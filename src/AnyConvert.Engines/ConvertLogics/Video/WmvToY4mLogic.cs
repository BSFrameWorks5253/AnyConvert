using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → YUV4MPEG2.</summary>
public sealed class WmvToY4mLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to YUV4MPEG2";
}
