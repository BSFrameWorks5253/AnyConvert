using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → AMR.</summary>
public sealed class MusicxmlToAmrLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to AMR";
}
