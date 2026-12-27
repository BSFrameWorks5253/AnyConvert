using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → MP3.</summary>
public sealed class AuToMp3Logic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to MP3";
}
