using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → WAV.</summary>
public sealed class QtaToWavLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to WAV";
}
