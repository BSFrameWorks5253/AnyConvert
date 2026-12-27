using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → MP2.</summary>
public sealed class DssToMp2Logic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to MP2";
}
