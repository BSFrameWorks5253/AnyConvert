using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → OGV.</summary>
public sealed class Y4mToOgvLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to OGV";
}
