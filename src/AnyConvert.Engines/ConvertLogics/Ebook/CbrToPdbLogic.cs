using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → PDB.</summary>
public sealed class CbrToPdbLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to PDB";
}
