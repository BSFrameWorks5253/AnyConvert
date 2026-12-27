using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → W64.</summary>
public sealed class Mp2ToW64Logic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to W64";
}
