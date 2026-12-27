using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → VOC.</summary>
public sealed class MusicxmlToVocLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to VOC";
}
