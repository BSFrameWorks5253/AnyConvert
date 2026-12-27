using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → WEBM.</summary>
public sealed class H264ToWebmLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to WEBM";
}
