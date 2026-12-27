using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MusicXML.</summary>
public sealed class SwfToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MusicXML";
}
