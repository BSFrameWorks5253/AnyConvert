using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → AIFF.</summary>
public sealed class WavToAiffLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to AIFF";
}
