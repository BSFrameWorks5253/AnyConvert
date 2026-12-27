using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → MIDI.</summary>
public sealed class Ac3ToMidLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to MIDI";
}
