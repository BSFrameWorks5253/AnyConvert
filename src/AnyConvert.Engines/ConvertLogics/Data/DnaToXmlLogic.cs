using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → XML.</summary>
public sealed class DnaToXmlLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to XML";
}
