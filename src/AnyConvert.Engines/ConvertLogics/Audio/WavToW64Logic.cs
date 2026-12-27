using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → W64.</summary>
public sealed class WavToW64Logic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to W64";
}
