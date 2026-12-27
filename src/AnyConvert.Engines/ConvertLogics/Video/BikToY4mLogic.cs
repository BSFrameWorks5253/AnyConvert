using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → YUV4MPEG2.</summary>
public sealed class BikToY4mLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to YUV4MPEG2";
}
