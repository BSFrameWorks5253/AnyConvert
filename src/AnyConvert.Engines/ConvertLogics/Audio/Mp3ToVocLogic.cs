using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → VOC.</summary>
public sealed class Mp3ToVocLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to VOC";
}
