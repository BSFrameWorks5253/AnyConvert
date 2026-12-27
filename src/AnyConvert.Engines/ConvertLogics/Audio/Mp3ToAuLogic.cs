using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → AU.</summary>
public sealed class Mp3ToAuLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to AU";
}
