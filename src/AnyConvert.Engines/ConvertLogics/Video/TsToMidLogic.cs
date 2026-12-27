using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MIDI.</summary>
public sealed class TsToMidLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MIDI";
}
