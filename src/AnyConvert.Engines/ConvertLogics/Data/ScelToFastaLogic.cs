using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → FASTA.</summary>
public sealed class ScelToFastaLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to FASTA";
}
