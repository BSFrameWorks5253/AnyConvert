using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MIDI.</summary>
public sealed class SwfToMidLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MIDI";
}
