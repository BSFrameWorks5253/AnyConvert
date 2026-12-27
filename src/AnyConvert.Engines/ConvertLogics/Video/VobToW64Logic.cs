using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → W64.</summary>
public sealed class VobToW64Logic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to W64";
}
