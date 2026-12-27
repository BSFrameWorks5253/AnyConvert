using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MIDI.</summary>
public sealed class WmvToMidLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MIDI";
}
