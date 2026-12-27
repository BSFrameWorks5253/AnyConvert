using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → ACT (Adobe Color Table).</summary>
public sealed class VcfToActLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to ACT (Adobe Color Table)";
}
