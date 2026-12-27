using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → MIDI.</summary>
public sealed class Eac3ToMidLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to MIDI";
}
