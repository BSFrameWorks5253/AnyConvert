using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → W64.</summary>
public sealed class Threeg2ToW64Logic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to W64";
}
