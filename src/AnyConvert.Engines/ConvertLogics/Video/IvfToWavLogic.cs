using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → WAV.</summary>
public sealed class IvfToWavLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to WAV";
}
