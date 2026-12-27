using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MP3.</summary>
public sealed class CavsToMp3Logic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MP3";
}
