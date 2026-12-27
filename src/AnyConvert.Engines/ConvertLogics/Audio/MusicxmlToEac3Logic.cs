using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → E-AC3.</summary>
public sealed class MusicxmlToEac3Logic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to E-AC3";
}
