using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → AIFF.</summary>
public sealed class H264ToAiffLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to AIFF";
}
