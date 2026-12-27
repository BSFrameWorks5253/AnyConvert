using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → MusicXML.</summary>
public sealed class IfoToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to MusicXML";
}
