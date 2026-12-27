using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → WAV.</summary>
public sealed class WmaToWavLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to WAV";
}
