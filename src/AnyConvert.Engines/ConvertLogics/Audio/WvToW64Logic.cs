using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → W64.</summary>
public sealed class WvToW64Logic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to W64";
}
