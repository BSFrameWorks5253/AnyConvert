using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → WAV.</summary>
public sealed class TsToWavLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to WAV";
}
