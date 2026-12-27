using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MP3.</summary>
public sealed class OgvToMp3Logic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MP3";
}
