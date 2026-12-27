using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → GPL (GIMP palette).</summary>
public sealed class VcfToGplLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to GPL (GIMP palette)";
}
