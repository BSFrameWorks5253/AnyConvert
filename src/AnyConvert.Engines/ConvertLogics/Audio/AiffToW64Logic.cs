using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → W64.</summary>
public sealed class AiffToW64Logic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to W64";
}
