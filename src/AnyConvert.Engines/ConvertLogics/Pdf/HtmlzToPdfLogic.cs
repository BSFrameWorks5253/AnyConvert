using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for HTMLZ → PDF.</summary>
public sealed class HtmlzToPdfLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "HTMLZ to PDF";
}
