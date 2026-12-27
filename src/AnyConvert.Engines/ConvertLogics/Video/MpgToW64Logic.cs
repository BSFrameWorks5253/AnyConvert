using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → W64.</summary>
public sealed class MpgToW64Logic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to W64";
}
