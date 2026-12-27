using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → MusicXML.</summary>
public sealed class NovToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to MusicXML";
}
