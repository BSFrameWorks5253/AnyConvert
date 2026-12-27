using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro 7 XML (Premiere) → FASTA.</summary>
public sealed class Fcp7xmlToFastaLogic : ConversionPairLogicBase
{
    public override string From => "fcp7xml";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro 7 XML (Premiere) to FASTA";
}
