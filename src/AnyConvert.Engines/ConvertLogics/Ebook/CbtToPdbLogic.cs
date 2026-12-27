using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → PDB.</summary>
public sealed class CbtToPdbLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to PDB";
}
