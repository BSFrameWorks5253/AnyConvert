using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MusicXML.</summary>
public sealed class BikToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MusicXML";
}
