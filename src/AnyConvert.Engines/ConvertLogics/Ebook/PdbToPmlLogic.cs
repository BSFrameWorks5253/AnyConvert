using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → PML.</summary>
public sealed class PdbToPmlLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to PML";
}
