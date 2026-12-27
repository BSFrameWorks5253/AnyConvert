using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → YUV4MPEG2.</summary>
public sealed class M4vToY4mLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to YUV4MPEG2";
}
