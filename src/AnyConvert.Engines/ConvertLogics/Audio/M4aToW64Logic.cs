using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4A → W64.</summary>
public sealed class M4aToW64Logic : ConversionPairLogicBase
{
    public override string From => "m4a";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4A to W64";
}
