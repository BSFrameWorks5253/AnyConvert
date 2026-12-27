using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → XLS.</summary>
public sealed class TsvToXlsLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to XLS";
}
