using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → XLSX.</summary>
public sealed class NumbersToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to XLSX";
}
