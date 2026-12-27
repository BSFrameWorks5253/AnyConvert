using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → W64.</summary>
public sealed class UsmToW64Logic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to W64";
}
