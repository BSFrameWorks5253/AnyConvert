using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → MusicXML.</summary>
public sealed class Ac3ToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to MusicXML";
}
