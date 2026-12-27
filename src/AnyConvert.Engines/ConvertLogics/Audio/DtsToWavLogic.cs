using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → WAV.</summary>
public sealed class DtsToWavLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to WAV";
}
