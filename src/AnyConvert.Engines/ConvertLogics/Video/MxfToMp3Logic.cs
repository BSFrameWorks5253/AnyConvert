using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MP3.</summary>
public sealed class MxfToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MP3";
}
