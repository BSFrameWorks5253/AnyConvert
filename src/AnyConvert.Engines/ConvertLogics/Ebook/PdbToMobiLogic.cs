using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → MOBI.</summary>
public sealed class PdbToMobiLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to MOBI";
}
