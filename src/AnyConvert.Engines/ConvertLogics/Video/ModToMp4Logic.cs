using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MP4.</summary>
public sealed class ModToMp4Logic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MP4";
}
