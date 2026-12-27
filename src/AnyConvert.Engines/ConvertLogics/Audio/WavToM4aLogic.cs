using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → M4A.</summary>
public sealed class WavToM4aLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to M4A";
}
