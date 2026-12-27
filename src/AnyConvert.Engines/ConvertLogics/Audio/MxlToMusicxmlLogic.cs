using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → MusicXML.</summary>
public sealed class MxlToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to MusicXML";
}
