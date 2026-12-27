using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → MP3.</summary>
public sealed class Ac3ToMp3Logic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to MP3";
}
