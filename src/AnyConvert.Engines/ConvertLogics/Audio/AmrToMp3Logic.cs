using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → MP3.</summary>
public sealed class AmrToMp3Logic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to MP3";
}
