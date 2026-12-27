using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MusicXML.</summary>
public sealed class ThreegpToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MusicXML";
}
