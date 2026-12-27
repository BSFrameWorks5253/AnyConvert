using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → XLSM.</summary>
public sealed class NumbersToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to XLSM";
}
