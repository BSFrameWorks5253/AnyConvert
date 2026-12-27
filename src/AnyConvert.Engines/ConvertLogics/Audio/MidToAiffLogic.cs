using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → AIFF.</summary>
public sealed class MidToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to AIFF";
}
