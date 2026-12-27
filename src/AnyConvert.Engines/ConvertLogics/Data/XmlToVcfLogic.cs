using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → vCard.</summary>
public sealed class XmlToVcfLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to vCard";
}
