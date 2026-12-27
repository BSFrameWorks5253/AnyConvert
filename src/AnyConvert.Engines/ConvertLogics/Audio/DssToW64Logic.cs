using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → W64.</summary>
public sealed class DssToW64Logic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to W64";
}
