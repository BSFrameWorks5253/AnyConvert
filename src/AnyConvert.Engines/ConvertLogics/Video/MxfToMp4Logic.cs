using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MP4.</summary>
public sealed class MxfToMp4Logic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MP4";
}
