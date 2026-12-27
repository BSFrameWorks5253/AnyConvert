using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → TXTZ.</summary>
public sealed class PdbToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to TXTZ";
}
