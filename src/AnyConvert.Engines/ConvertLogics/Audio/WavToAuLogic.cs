using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → AU.</summary>
public sealed class WavToAuLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to AU";
}
