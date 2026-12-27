using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MIDI.</summary>
public sealed class DavToMidLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MIDI";
}
