using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → WAV.</summary>
public sealed class TakToWavLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to WAV";
}
