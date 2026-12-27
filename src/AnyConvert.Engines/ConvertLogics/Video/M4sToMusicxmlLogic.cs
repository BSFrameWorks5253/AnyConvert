using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → MusicXML.</summary>
public sealed class M4sToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to MusicXML";
}
