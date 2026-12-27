using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → MusicXML.</summary>
public sealed class AmrToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to MusicXML";
}
