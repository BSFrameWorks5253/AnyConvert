using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → W64.</summary>
public sealed class Mp4ToW64Logic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to W64";
}
