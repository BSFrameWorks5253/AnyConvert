using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → PDB.</summary>
public sealed class KepubToPdbLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to PDB";
}
