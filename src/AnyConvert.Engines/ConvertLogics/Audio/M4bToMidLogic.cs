using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4B → MIDI.</summary>
public sealed class M4bToMidLogic : ConversionPairLogicBase
{
    public override string From => "m4b";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4B to MIDI";
}
