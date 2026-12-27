using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MusicXML.</summary>
public sealed class IvfToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MusicXML";
}
