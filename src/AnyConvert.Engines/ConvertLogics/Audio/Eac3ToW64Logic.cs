using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → W64.</summary>
public sealed class Eac3ToW64Logic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to W64";
}
