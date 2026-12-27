using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → YUV4MPEG2.</summary>
public sealed class M4sToY4mLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to YUV4MPEG2";
}
