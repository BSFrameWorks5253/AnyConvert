using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MP3.</summary>
public sealed class ModToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MP3";
}
