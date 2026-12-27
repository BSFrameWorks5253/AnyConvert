using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for ODS → XLSX.</summary>
public sealed class OdsToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "ODS to XLSX";
}
