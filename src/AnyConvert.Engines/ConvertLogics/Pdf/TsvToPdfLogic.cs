using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for TSV → PDF.</summary>
public sealed class TsvToPdfLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "TSV to PDF";
}
