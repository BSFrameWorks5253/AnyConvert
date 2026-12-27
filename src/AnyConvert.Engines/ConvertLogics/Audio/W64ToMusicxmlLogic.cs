using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → MusicXML.</summary>
public sealed class W64ToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to MusicXML";
}
