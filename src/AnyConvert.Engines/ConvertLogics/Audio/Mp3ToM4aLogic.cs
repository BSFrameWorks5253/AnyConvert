using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → M4A.</summary>
public sealed class Mp3ToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to M4A";
}
