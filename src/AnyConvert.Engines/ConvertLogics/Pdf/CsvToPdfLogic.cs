using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CSV → PDF.</summary>
public sealed class CsvToPdfLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CSV to PDF";
}
