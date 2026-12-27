using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → OGG.</summary>
public sealed class MusicxmlToOggLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to OGG";
}
