using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → LRF.</summary>
public sealed class PdbToLrfLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to LRF";
}
