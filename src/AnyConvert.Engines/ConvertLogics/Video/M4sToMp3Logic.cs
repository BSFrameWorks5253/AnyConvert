using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → MP3.</summary>
public sealed class M4sToMp3Logic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to MP3";
}
