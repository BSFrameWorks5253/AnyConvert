using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class DnaToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to Final Cut Pro 7 XML (Premiere)";
}
