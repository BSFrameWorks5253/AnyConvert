using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → MP2.</summary>
public sealed class DtsToMp2Logic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to MP2";
}
