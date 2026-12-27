using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MusicXML.</summary>
public sealed class OgvToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MusicXML";
}
