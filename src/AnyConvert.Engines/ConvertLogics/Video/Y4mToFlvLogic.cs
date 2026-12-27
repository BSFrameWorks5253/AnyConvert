using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → FLV.</summary>
public sealed class Y4mToFlvLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to FLV";
}
