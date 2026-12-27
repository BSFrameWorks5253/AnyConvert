using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PAM → PDF.</summary>
public sealed class PamToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PAM to PDF";
}
