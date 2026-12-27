using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → MP3.</summary>
public sealed class OpusToMp3Logic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to MP3";
}
