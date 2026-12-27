using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → MusicXML.</summary>
public sealed class DtsToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to MusicXML";
}
