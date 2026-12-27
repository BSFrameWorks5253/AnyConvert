using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → W64.</summary>
public sealed class MpcToW64Logic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to W64";
}
