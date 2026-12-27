using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → E-AC3.</summary>
public sealed class Mp3ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to E-AC3";
}
