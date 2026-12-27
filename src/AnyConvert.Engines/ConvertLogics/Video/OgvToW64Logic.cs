using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → W64.</summary>
public sealed class OgvToW64Logic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to W64";
}
