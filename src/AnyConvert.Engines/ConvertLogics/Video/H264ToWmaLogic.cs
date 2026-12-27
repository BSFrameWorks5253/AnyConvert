using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → WMA.</summary>
public sealed class H264ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to WMA";
}
