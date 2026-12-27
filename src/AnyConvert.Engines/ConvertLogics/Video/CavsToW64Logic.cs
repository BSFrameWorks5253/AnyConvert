using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → W64.</summary>
public sealed class CavsToW64Logic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to W64";
}
