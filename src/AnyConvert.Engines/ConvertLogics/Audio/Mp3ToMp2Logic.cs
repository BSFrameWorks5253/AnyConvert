using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → MP2.</summary>
public sealed class Mp3ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to MP2";
}
