using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → MP2.</summary>
public sealed class H264ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to MP2";
}
