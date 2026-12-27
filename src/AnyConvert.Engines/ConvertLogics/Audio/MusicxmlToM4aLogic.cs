using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → M4A.</summary>
public sealed class MusicxmlToM4aLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to M4A";
}
