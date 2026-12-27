using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → MP2.</summary>
public sealed class M2tsToMp2Logic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to MP2";
}
