using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → XLSX.</summary>
public sealed class OtsToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to XLSX";
}
