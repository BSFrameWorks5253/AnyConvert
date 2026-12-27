using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → MP3.</summary>
public sealed class Aup4ToMp3Logic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to MP3";
}
