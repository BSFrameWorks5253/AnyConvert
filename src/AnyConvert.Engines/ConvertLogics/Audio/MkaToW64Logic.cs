using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → W64.</summary>
public sealed class MkaToW64Logic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to W64";
}
