using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → MusicXML.</summary>
public sealed class WebaToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to MusicXML";
}
