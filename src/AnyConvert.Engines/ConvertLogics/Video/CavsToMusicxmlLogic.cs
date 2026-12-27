using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MusicXML.</summary>
public sealed class CavsToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MusicXML";
}
