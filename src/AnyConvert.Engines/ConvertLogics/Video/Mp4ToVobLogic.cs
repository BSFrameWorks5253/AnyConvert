using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → VOB.</summary>
public sealed class Mp4ToVobLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to VOB";
}
