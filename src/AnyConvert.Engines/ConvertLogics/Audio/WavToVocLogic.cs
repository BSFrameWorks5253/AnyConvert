using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → VOC.</summary>
public sealed class WavToVocLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to VOC";
}
