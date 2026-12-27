using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → W64.</summary>
public sealed class FlvToW64Logic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to W64";
}
