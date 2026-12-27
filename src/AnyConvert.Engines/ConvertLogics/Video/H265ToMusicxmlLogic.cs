using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → MusicXML.</summary>
public sealed class H265ToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to MusicXML";
}
