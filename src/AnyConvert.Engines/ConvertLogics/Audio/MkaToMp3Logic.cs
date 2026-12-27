using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → MP3.</summary>
public sealed class MkaToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to MP3";
}
