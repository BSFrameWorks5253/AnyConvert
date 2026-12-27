using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → MP3.</summary>
public sealed class ApeToMp3Logic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to MP3";
}
