using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MP3.</summary>
public sealed class RmToMp3Logic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MP3";
}
