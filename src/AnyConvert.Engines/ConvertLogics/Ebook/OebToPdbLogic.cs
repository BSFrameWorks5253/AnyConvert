using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → PDB.</summary>
public sealed class OebToPdbLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to PDB";
}
