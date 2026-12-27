using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → MusicXML.</summary>
public sealed class WmaToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to MusicXML";
}
