using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → CBZ.</summary>
public sealed class PdbToCbzLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to CBZ";
}
