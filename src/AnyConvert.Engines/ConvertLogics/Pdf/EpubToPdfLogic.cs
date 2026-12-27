using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for EPUB → PDF.</summary>
public sealed class EpubToPdfLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "EPUB to PDF";
}
