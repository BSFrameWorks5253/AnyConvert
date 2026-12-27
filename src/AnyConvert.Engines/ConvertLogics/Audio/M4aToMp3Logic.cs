using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4A → MP3.</summary>
public sealed class M4aToMp3Logic : ConversionPairLogicBase
{
    public override string From => "m4a";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4A to MP3";
}
