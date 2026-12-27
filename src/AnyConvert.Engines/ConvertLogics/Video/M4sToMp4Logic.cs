using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → MP4.</summary>
public sealed class M4sToMp4Logic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to MP4";
}
