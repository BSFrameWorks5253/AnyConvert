using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MP2.</summary>
public sealed class VobToMp2Logic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MP2";
}
