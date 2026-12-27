using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → MP3.</summary>
public sealed class MidToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to MP3";
}
