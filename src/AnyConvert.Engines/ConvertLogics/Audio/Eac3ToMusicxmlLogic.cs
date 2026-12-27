using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → MusicXML.</summary>
public sealed class Eac3ToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to MusicXML";
}
