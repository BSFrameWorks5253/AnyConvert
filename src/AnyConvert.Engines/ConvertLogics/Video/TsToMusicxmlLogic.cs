using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MusicXML.</summary>
public sealed class TsToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MusicXML";
}
