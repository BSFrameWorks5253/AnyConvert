using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → vCard.</summary>
public sealed class RisToVcfLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to vCard";
}
