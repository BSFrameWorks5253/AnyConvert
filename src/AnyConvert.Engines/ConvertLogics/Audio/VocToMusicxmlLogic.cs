using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → MusicXML.</summary>
public sealed class VocToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to MusicXML";
}
