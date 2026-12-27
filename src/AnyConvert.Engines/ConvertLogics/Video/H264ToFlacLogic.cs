using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → FLAC.</summary>
public sealed class H264ToFlacLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to FLAC";
}
