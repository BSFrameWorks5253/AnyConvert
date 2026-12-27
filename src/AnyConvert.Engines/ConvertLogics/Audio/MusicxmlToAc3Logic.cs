using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → AC3.</summary>
public sealed class MusicxmlToAc3Logic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to AC3";
}
