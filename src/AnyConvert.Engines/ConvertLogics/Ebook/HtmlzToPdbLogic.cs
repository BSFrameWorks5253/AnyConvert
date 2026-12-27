using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → PDB.</summary>
public sealed class HtmlzToPdbLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to PDB";
}
