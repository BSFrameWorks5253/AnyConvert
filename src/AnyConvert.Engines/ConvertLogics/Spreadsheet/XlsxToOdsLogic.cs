using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSX → ODS.</summary>
public sealed class XlsxToOdsLogic : ConversionPairLogicBase
{
    public override string From => "xlsx";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSX to ODS";
}
