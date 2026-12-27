using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → AAC.</summary>
public sealed class MusicxmlToAacLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to AAC";
}
