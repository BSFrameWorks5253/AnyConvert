using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → PDB.</summary>
public sealed class LitToPdbLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to PDB";
}
