using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → M4B.</summary>
public sealed class MusicxmlToM4bLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to M4B";
}
