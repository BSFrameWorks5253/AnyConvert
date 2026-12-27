using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → YUV4MPEG2.</summary>
public sealed class IvfToY4mLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to YUV4MPEG2";
}
