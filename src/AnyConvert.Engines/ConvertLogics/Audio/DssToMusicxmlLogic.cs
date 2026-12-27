using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → MusicXML.</summary>
public sealed class DssToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to MusicXML";
}
