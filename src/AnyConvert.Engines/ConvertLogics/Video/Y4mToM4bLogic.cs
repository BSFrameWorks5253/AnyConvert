using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → M4B.</summary>
public sealed class Y4mToM4bLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to M4B";
}
