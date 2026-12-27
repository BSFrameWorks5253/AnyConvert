using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → WMA.</summary>
public sealed class Mp4ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to WMA";
}
