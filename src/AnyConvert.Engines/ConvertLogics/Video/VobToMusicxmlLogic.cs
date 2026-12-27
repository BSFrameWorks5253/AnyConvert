using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MusicXML.</summary>
public sealed class VobToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MusicXML";
}
