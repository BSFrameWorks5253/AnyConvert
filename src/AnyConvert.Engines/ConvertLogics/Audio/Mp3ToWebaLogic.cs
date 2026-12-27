using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → WEBA.</summary>
public sealed class Mp3ToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to WEBA";
}
