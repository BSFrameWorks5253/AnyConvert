using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MP2.</summary>
public sealed class TsToMp2Logic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MP2";
}
