using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → PDB.</summary>
public sealed class MobiToPdbLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to PDB";
}
