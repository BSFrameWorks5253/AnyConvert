using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → vCard.</summary>
public sealed class GbToVcfLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to vCard";
}
