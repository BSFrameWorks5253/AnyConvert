using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → MP2.</summary>
public sealed class WavToMp2Logic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to MP2";
}
