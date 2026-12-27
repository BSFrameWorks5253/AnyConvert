using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → MIDI.</summary>
public sealed class Mp3ToMidLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to MIDI";
}
