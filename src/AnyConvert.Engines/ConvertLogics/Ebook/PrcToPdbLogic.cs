using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → PDB.</summary>
public sealed class PrcToPdbLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to PDB";
}
