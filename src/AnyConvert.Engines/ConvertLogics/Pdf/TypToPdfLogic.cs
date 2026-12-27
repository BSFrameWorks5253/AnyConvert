using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Typst → PDF.</summary>
public sealed class TypToPdfLogic : ConversionPairLogicBase
{
    public override string From => "typ";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Typst to PDF";
}
