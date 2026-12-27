using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MIDI.</summary>
public sealed class WebmToMidLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MIDI";
}
