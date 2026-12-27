using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → GPL (GIMP palette).</summary>
public sealed class FastaToGplLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to GPL (GIMP palette)";
}
