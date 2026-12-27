using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → AAC.</summary>
public sealed class WavToAacLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to AAC";
}
