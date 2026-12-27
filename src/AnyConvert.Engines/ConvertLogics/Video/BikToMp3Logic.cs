using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MP3.</summary>
public sealed class BikToMp3Logic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MP3";
}
