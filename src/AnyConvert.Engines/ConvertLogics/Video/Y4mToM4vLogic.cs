using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → M4V.</summary>
public sealed class Y4mToM4vLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to M4V";
}
