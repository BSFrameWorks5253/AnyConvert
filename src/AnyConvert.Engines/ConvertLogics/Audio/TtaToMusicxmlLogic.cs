using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → MusicXML.</summary>
public sealed class TtaToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to MusicXML";
}
