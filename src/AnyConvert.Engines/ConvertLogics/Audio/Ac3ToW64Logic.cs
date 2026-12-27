using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → W64.</summary>
public sealed class Ac3ToW64Logic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to W64";
}
