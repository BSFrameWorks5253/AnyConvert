using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → CAF.</summary>
public sealed class MusicxmlToCafLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to CAF";
}
