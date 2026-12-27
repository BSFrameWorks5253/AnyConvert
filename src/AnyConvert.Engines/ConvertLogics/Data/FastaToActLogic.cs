using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → ACT (Adobe Color Table).</summary>
public sealed class FastaToActLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to ACT (Adobe Color Table)";
}
