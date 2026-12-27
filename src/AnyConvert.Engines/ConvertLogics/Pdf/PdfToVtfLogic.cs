using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → Valve Texture (VTF).</summary>
public sealed class PdfToVtfLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to Valve Texture (VTF)";
}
