using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → MP3.</summary>
public sealed class CafToMp3Logic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to MP3";
}
