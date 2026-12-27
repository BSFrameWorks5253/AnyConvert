using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → WAV.</summary>
public sealed class NutToWavLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to WAV";
}
