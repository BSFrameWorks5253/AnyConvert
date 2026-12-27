using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → WAV.</summary>
public sealed class TtaToWavLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to WAV";
}
