using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → MP3.</summary>
public sealed class WmaToMp3Logic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to MP3";
}
