using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → M4R.</summary>
public sealed class MidToM4rLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to M4R";
}
