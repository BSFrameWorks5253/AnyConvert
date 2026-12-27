using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class FastaToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to Final Cut Pro 7 XML (Premiere)";
}
