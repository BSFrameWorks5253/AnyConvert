using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → MP3.</summary>
public sealed class TtaToMp3Logic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to MP3";
}
