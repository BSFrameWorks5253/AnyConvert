using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → YUV4MPEG2.</summary>
public sealed class CavsToY4mLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to YUV4MPEG2";
}
