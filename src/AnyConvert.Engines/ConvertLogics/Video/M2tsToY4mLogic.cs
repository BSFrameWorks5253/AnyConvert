using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → YUV4MPEG2.</summary>
public sealed class M2tsToY4mLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to YUV4MPEG2";
}
