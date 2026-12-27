using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → E-AC3.</summary>
public sealed class Mp4ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to E-AC3";
}
