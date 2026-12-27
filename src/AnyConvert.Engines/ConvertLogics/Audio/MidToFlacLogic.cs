using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → FLAC.</summary>
public sealed class MidToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to FLAC";
}
