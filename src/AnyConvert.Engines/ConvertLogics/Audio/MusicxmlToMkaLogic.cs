using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → MKA.</summary>
public sealed class MusicxmlToMkaLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to MKA";
}
