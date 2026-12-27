using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → PDB.</summary>
public sealed class RbToPdbLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to PDB";
}
