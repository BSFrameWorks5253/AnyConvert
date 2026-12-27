using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → W64.</summary>
public sealed class VocToW64Logic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to W64";
}
