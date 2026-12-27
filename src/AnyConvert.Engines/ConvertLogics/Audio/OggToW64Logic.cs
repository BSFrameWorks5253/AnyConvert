using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → W64.</summary>
public sealed class OggToW64Logic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to W64";
}
