using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → MIDI.</summary>
public sealed class OpusToMidLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to MIDI";
}
