using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → TTA.</summary>
public sealed class WavToTtaLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to TTA";
}
