using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MusicXML.</summary>
public sealed class UsmToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MusicXML";
}
