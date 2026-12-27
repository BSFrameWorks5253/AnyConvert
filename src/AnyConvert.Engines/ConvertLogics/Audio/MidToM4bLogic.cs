using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → M4B.</summary>
public sealed class MidToM4bLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to M4B";
}
