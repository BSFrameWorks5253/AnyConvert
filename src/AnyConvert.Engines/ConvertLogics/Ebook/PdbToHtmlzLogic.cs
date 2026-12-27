using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → HTMLZ.</summary>
public sealed class PdbToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to HTMLZ";
}
