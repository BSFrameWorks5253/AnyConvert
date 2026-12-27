using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → GenBank.</summary>
public sealed class VcfToGbLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to GenBank";
}
