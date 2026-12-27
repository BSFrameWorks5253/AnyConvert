using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → MP3.</summary>
public sealed class NovToMp3Logic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to MP3";
}
