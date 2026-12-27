using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → W64.</summary>
public sealed class TsToW64Logic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to W64";
}
