using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for XM (FastTracker 2 module) → MusicXML.</summary>
public sealed class XmToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "xm";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "XM (FastTracker 2 module) to MusicXML";
}
