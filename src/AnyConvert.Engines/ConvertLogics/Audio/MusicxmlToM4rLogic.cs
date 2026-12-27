using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → M4R.</summary>
public sealed class MusicxmlToM4rLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to M4R";
}
