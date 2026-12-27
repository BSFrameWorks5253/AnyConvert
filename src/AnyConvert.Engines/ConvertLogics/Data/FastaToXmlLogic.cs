using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → XML.</summary>
public sealed class FastaToXmlLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to XML";
}
