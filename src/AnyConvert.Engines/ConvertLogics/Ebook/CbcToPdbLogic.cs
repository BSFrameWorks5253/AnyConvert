using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → PDB.</summary>
public sealed class CbcToPdbLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to PDB";
}
