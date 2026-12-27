using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Access database (Jet 4) → FASTA.</summary>
public sealed class MdbToFastaLogic : ConversionPairLogicBase
{
    public override string From => "mdb";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Access database (Jet 4) to FASTA";
}
