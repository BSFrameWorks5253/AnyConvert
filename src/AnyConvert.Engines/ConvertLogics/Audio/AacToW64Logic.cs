using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → W64.</summary>
public sealed class AacToW64Logic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to W64";
}
