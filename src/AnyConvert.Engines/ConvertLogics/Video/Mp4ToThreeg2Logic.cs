using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → 3G2.</summary>
public sealed class Mp4ToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to 3G2";
}
