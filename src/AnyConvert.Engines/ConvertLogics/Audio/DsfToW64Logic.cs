using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → W64.</summary>
public sealed class DsfToW64Logic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to W64";
}
