using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MIDI.</summary>
public sealed class AviToMidLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MIDI";
}
