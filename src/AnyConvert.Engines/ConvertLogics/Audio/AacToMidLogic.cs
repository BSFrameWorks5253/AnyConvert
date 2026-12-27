using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → MIDI.</summary>
public sealed class AacToMidLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to MIDI";
}
