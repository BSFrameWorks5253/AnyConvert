using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MIDI.</summary>
public sealed class MkvToMidLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MIDI";
}
