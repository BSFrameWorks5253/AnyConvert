using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MusicXML.</summary>
public sealed class AviToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MusicXML";
}
