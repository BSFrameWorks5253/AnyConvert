using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MusicXML.</summary>
public sealed class DvToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MusicXML";
}
