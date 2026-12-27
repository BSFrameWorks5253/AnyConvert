using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → W64.</summary>
public sealed class Aup4ToW64Logic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to W64";
}
