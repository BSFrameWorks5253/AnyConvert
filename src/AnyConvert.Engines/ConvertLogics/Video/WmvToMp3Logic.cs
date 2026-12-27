using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MP3.</summary>
public sealed class WmvToMp3Logic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MP3";
}
