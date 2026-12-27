using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → 3GP.</summary>
public sealed class Mp4ToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to 3GP";
}
