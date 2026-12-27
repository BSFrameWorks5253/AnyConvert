using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MP3.</summary>
public sealed class NutToMp3Logic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MP3";
}
