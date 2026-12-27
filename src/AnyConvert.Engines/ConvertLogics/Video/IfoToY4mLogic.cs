using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → YUV4MPEG2.</summary>
public sealed class IfoToY4mLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to YUV4MPEG2";
}
