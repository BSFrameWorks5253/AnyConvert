using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → WAV.</summary>
public sealed class WebaToWavLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to WAV";
}
