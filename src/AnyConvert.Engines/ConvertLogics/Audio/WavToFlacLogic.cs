using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → FLAC.</summary>
public sealed class WavToFlacLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to FLAC";
}
