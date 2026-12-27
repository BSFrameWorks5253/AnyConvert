using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → OGV.</summary>
public sealed class Mp4ToOgvLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to OGV";
}
