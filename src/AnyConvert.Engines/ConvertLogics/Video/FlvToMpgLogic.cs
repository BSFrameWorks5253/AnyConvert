using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MPEG.</summary>
public sealed class FlvToMpgLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MPEG";
}
