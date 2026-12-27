using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → AVI.</summary>
public sealed class Y4mToAviLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to AVI";
}
