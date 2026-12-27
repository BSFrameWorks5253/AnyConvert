using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → AIFF.</summary>
public sealed class Mp3ToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to AIFF";
}
