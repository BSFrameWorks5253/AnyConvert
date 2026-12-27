using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → WAV.</summary>
public sealed class DffToWavLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to WAV";
}
