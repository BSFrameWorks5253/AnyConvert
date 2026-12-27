using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → M4R.</summary>
public sealed class Mp3ToM4rLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to M4R";
}
