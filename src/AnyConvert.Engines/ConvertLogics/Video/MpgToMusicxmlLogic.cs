using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MusicXML.</summary>
public sealed class MpgToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MusicXML";
}
