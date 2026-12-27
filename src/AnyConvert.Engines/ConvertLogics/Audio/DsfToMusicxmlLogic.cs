using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → MusicXML.</summary>
public sealed class DsfToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to MusicXML";
}
