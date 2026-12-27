using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4B → MusicXML.</summary>
public sealed class M4bToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "m4b";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4B to MusicXML";
}
