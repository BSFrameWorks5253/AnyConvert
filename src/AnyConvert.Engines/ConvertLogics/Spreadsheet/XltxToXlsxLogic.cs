using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLTX → XLSX.</summary>
public sealed class XltxToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLTX to XLSX";
}
