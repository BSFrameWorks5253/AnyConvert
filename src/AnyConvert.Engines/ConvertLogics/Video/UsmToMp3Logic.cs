using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MP3.</summary>
public sealed class UsmToMp3Logic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MP3";
}
