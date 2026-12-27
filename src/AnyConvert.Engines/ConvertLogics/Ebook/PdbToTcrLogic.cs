using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → TCR.</summary>
public sealed class PdbToTcrLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to TCR";
}
