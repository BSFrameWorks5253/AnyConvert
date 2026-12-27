using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → W64.</summary>
public sealed class Y4mToW64Logic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to W64";
}
