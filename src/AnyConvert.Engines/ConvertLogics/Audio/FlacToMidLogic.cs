using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → MIDI.</summary>
public sealed class FlacToMidLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to MIDI";
}
