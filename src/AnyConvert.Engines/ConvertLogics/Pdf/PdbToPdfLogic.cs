using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDB → PDF.</summary>
public sealed class PdbToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDB to PDF";
}
