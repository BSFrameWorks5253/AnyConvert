using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → WAV.</summary>
public sealed class AuToWavLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to WAV";
}
