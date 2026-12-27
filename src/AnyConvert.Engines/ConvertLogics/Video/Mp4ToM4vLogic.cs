using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → M4V.</summary>
public sealed class Mp4ToM4vLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to M4V";
}
