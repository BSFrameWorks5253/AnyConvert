using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → W64.</summary>
public sealed class OpusToW64Logic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to W64";
}
