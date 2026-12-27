using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → MP3.</summary>
public sealed class SpxToMp3Logic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to MP3";
}
