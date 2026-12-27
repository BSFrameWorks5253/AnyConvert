using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → WMA.</summary>
public sealed class Mp3ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to WMA";
}
