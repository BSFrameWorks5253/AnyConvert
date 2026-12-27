using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MusicXML.</summary>
public sealed class WtvToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MusicXML";
}
