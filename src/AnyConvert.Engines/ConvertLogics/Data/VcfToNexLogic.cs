using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → NEXUS.</summary>
public sealed class VcfToNexLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to NEXUS";
}
