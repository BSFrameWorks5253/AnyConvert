using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class VcfToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to Final Cut Pro 7 XML (Premiere)";
}
