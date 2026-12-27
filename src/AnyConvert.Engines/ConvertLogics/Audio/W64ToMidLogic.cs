using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → MIDI.</summary>
public sealed class W64ToMidLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to MIDI";
}
