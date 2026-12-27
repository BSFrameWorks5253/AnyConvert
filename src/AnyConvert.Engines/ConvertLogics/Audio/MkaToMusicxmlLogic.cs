using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → MusicXML.</summary>
public sealed class MkaToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to MusicXML";
}
