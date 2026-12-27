using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → JSON.</summary>
public sealed class VcfToJsonLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to JSON";
}
