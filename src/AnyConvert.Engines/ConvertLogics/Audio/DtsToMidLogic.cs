using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → MIDI.</summary>
public sealed class DtsToMidLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to MIDI";
}
