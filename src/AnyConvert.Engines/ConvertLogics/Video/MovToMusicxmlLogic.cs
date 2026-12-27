using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MusicXML.</summary>
public sealed class MovToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MusicXML";
}
