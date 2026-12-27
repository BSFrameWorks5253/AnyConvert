using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → W64.</summary>
public sealed class NutToW64Logic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to W64";
}
