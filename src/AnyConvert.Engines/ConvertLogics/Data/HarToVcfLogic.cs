using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → vCard.</summary>
public sealed class HarToVcfLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to vCard";
}
