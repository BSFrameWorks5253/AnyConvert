using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → W64.</summary>
public sealed class DtsToW64Logic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to W64";
}
