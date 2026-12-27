using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → AC3.</summary>
public sealed class WavToAc3Logic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to AC3";
}
