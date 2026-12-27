using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → 3GP.</summary>
public sealed class Y4mToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to 3GP";
}
