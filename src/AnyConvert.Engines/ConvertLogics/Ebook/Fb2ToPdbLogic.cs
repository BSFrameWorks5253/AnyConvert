using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → PDB.</summary>
public sealed class Fb2ToPdbLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to PDB";
}
