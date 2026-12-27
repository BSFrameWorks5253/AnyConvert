using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → MusicXML.</summary>
public sealed class TakToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to MusicXML";
}
