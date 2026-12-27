using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → GPL (GIMP palette).</summary>
public sealed class DnaToGplLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to GPL (GIMP palette)";
}
