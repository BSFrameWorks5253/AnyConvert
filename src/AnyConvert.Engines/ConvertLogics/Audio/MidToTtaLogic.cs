using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → TTA.</summary>
public sealed class MidToTtaLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to TTA";
}
