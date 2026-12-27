using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → W64.</summary>
public sealed class WebmToW64Logic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to W64";
}
