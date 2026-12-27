using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → W64.</summary>
public sealed class AmrToW64Logic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to W64";
}
