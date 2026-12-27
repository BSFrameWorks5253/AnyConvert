using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → MP3.</summary>
public sealed class TakToMp3Logic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to MP3";
}
