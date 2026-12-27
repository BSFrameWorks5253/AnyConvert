using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for HTML → PDF.</summary>
public sealed class HtmlToPdfLogic : ConversionPairLogicBase
{
    public override string From => "html";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "HTML to PDF";
}
