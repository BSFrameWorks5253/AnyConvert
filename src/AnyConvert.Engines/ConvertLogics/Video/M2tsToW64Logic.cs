using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → W64.</summary>
public sealed class M2tsToW64Logic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to W64";
}
