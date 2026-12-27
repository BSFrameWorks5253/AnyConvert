using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PAM.</summary>
public sealed class PdfToPamLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PAM";
}
