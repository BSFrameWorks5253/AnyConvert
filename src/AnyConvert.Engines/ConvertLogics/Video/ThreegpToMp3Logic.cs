using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MP3.</summary>
public sealed class ThreegpToMp3Logic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MP3";
}
