using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → W64.</summary>
public sealed class AviToW64Logic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to W64";
}
