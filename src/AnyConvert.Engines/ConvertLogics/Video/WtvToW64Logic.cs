using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → W64.</summary>
public sealed class WtvToW64Logic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to W64";
}
