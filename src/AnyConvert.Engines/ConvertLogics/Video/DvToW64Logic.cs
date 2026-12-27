using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → W64.</summary>
public sealed class DvToW64Logic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to W64";
}
