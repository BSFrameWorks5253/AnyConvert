using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MusicXML.</summary>
public sealed class WmvToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MusicXML";
}
