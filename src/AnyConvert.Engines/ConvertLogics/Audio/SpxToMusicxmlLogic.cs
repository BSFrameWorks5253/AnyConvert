using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → MusicXML.</summary>
public sealed class SpxToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to MusicXML";
}
