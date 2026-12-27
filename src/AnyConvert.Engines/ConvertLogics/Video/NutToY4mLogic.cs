using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → YUV4MPEG2.</summary>
public sealed class NutToY4mLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to YUV4MPEG2";
}
