using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → W64.</summary>
public sealed class FlcToW64Logic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to W64";
}
