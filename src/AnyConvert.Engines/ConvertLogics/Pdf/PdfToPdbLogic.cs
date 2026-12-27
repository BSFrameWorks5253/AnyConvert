using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PDB.</summary>
public sealed class PdfToPdbLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PDB";
}
