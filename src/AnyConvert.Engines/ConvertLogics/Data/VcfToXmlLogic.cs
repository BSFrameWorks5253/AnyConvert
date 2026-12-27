using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → XML.</summary>
public sealed class VcfToXmlLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to XML";
}
