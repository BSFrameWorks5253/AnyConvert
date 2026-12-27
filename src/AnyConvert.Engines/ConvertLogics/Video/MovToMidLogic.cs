using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MIDI.</summary>
public sealed class MovToMidLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MIDI";
}
