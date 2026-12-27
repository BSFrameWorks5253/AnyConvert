using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → FASTA.</summary>
public sealed class XmlToFastaLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to FASTA";
}
