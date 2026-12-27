using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → CAF.</summary>
public sealed class WavToCafLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to CAF";
}
