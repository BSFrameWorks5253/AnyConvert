using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → WAV.</summary>
public sealed class VocToWavLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to WAV";
}
