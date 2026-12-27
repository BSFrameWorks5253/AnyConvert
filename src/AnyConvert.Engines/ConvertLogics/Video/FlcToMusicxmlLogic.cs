using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MusicXML.</summary>
public sealed class FlcToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MusicXML";
}
