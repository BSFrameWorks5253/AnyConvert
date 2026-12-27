using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → OPUS.</summary>
public sealed class Y4mToOpusLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to OPUS";
}
