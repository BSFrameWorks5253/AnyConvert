using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → WEBA.</summary>
public sealed class MusicxmlToWebaLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to WEBA";
}
