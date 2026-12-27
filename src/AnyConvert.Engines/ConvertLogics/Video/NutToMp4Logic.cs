using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MP4.</summary>
public sealed class NutToMp4Logic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MP4";
}
