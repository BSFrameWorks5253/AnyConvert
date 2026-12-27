using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → MusicXML.</summary>
public sealed class QtaToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to MusicXML";
}
