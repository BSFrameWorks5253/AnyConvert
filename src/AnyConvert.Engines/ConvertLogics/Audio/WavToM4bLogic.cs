using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → M4B.</summary>
public sealed class WavToM4bLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to M4B";
}
