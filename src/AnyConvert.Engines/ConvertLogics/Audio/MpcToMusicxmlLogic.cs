using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → MusicXML.</summary>
public sealed class MpcToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to MusicXML";
}
