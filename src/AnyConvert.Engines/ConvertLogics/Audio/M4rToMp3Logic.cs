using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → MP3.</summary>
public sealed class M4rToMp3Logic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to MP3";
}
