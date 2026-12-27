using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → MIDI.</summary>
public sealed class AiffToMidLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to MIDI";
}
