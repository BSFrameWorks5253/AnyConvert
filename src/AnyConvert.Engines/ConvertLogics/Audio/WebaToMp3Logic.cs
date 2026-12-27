using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → MP3.</summary>
public sealed class WebaToMp3Logic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to MP3";
}
