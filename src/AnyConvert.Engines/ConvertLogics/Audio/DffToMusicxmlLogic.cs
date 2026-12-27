using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → MusicXML.</summary>
public sealed class DffToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to MusicXML";
}
