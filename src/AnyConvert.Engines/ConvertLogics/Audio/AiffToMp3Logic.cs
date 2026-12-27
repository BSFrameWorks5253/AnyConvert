using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → MP3.</summary>
public sealed class AiffToMp3Logic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to MP3";
}
