using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MP4.</summary>
public sealed class BikToMp4Logic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MP4";
}
