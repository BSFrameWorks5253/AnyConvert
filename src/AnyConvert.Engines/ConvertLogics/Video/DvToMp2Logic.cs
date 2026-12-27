using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MP2.</summary>
public sealed class DvToMp2Logic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MP2";
}
