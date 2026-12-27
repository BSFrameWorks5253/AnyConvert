using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → EPUB.</summary>
public sealed class PdbToEpubLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to EPUB";
}
