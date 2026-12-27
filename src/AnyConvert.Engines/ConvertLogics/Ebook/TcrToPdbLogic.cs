using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → PDB.</summary>
public sealed class TcrToPdbLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to PDB";
}
