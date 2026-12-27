using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → E-AC3.</summary>
public sealed class WavToEac3Logic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to E-AC3";
}
