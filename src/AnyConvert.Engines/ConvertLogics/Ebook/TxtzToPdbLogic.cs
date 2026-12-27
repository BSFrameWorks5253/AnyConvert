using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → PDB.</summary>
public sealed class TxtzToPdbLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to PDB";
}
