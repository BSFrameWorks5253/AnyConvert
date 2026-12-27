using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → YUV4MPEG2.</summary>
public sealed class NovToY4mLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to YUV4MPEG2";
}
