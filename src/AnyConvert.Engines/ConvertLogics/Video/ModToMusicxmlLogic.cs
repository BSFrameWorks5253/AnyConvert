using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MusicXML.</summary>
public sealed class ModToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MusicXML";
}
