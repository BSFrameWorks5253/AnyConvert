using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → OGV.</summary>
public sealed class H264ToOgvLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to OGV";
}
