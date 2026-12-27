using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → CAF.</summary>
public sealed class MidToCafLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to CAF";
}
