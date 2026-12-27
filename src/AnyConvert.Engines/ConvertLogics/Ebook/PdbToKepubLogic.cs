using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → KEPUB.</summary>
public sealed class PdbToKepubLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to KEPUB";
}
