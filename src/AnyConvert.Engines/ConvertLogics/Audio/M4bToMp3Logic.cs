using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4B → MP3.</summary>
public sealed class M4bToMp3Logic : ConversionPairLogicBase
{
    public override string From => "m4b";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4B to MP3";
}
