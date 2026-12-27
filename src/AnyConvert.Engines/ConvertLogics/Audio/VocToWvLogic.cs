using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → WavPack.</summary>
public sealed class VocToWvLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to WavPack";
}
