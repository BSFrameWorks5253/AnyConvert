using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → MKA.</summary>
public sealed class WavToMkaLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to MKA";
}
