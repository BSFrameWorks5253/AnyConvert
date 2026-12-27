using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → W64.</summary>
public sealed class FlacToW64Logic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to W64";
}
