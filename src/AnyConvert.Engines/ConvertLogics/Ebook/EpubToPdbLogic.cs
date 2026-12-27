using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → PDB.</summary>
public sealed class EpubToPdbLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to PDB";
}
