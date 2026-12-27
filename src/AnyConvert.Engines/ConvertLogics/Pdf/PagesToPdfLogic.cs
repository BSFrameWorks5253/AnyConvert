using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Pages → PDF.</summary>
public sealed class PagesToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Pages to PDF";
}
