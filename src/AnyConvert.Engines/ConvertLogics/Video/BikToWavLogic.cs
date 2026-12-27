using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → WAV.</summary>
public sealed class BikToWavLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to WAV";
}
