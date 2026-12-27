using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → RB.</summary>
public sealed class PdbToRbLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to RB";
}
