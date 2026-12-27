using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MP3.</summary>
public sealed class IvfToMp3Logic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MP3";
}
