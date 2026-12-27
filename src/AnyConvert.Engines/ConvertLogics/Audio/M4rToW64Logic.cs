using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → W64.</summary>
public sealed class M4rToW64Logic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to W64";
}
