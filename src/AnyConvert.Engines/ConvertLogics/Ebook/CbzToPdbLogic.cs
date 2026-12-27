using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → PDB.</summary>
public sealed class CbzToPdbLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to PDB";
}
