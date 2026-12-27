using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MP3.</summary>
public sealed class VobToMp3Logic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MP3";
}
