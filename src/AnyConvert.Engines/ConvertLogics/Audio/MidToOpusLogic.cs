using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → OPUS.</summary>
public sealed class MidToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to OPUS";
}
