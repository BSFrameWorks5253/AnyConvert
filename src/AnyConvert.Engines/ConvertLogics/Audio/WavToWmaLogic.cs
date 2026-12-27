using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → WMA.</summary>
public sealed class WavToWmaLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to WMA";
}
