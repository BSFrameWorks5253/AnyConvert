using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → W64.</summary>
public sealed class ApeToW64Logic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to W64";
}
