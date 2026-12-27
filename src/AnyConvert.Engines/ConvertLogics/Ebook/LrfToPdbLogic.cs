using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → PDB.</summary>
public sealed class LrfToPdbLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to PDB";
}
