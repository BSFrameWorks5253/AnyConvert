using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → XLSM.</summary>
public sealed class TsvToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to XLSM";
}
