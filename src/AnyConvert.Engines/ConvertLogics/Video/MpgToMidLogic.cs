using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MIDI.</summary>
public sealed class MpgToMidLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MIDI";
}
