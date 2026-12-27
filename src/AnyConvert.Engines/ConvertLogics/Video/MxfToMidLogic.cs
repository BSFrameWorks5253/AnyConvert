using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MIDI.</summary>
public sealed class MxfToMidLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MIDI";
}
