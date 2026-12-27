using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → MP3.</summary>
public sealed class MpcToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to MP3";
}
