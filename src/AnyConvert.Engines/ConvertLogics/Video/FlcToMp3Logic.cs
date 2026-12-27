using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MP3.</summary>
public sealed class FlcToMp3Logic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MP3";
}
