using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MusicXML.</summary>
public sealed class MxfToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MusicXML";
}
