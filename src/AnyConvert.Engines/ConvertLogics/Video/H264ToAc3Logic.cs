using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → AC3.</summary>
public sealed class H264ToAc3Logic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to AC3";
}
