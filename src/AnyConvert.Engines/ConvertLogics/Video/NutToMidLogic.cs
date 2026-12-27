using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MIDI.</summary>
public sealed class NutToMidLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MIDI";
}
