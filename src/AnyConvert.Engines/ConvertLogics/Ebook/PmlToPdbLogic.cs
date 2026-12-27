using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → PDB.</summary>
public sealed class PmlToPdbLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to PDB";
}
