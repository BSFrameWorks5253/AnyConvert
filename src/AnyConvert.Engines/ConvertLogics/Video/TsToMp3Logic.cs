using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MP3.</summary>
public sealed class TsToMp3Logic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MP3";
}
