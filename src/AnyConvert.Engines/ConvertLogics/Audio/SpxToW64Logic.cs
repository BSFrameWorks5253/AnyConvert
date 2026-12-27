using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → W64.</summary>
public sealed class SpxToW64Logic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to W64";
}
