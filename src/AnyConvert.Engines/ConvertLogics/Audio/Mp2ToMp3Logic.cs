using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → MP3.</summary>
public sealed class Mp2ToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to MP3";
}
