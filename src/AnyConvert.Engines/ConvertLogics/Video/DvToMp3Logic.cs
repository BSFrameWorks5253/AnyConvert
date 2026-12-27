using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MP3.</summary>
public sealed class DvToMp3Logic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MP3";
}
