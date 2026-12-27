using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → YUV4MPEG2.</summary>
public sealed class TsToY4mLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to YUV4MPEG2";
}
