using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MIDI.</summary>
public sealed class VobToMidLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MIDI";
}
