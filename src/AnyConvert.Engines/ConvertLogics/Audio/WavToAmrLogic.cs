using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → AMR.</summary>
public sealed class WavToAmrLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to AMR";
}
