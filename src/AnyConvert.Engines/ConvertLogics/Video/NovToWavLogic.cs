using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → WAV.</summary>
public sealed class NovToWavLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to WAV";
}
