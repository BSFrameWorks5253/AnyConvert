using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → PDB.</summary>
public sealed class AzwToPdbLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to PDB";
}
