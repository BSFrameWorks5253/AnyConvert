using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → MP3.</summary>
public sealed class DffToMp3Logic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to MP3";
}
