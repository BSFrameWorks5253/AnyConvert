using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → MusicXML.</summary>
public sealed class CafToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to MusicXML";
}
