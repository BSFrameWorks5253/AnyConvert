using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → MusicXML.</summary>
public sealed class ApeToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to MusicXML";
}
