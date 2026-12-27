using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → OGG.</summary>
public sealed class WavToOggLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to OGG";
}
