using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MIDI.</summary>
public sealed class WtvToMidLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MIDI";
}
