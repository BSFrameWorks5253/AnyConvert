using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → M4A.</summary>
public sealed class H264ToM4aLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to M4A";
}
