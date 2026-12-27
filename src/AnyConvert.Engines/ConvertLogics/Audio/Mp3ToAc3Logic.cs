using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → AC3.</summary>
public sealed class Mp3ToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to AC3";
}
