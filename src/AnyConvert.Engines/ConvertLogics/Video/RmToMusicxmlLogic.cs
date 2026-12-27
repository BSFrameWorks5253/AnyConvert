using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MusicXML.</summary>
public sealed class RmToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MusicXML";
}
