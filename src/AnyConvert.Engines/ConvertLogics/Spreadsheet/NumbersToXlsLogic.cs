using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → XLS.</summary>
public sealed class NumbersToXlsLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to XLS";
}
